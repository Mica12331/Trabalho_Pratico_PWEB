using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyHotels.Gestao.Data.Entities;

namespace MyHotels.Gestao.Data
{
    public static class Inicializacao
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Criar Perfis (Roles)
            string[] roles = ["Administrador", "Funcionario", "Cliente"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Criar Utilizadores de Teste
            await CriarUtilizador(userManager, "admin@myhotels.pt", "Admin123!", "Carlos", "Admin", "Administrador", "Activo");
            await CriarUtilizador(userManager, "func@myhotels.pt", "Func123!", "Ana", "Funcionaria", "Funcionario", "Activo");
            await CriarUtilizador(userManager, "cliente@myhotels.pt", "Cliente123!", "Joao", "Cliente", "Cliente", "Activo");

            // 3. Criar Categorias iniciais
            if (!await context.Categorias.AnyAsync())
            {
                context.Categorias.AddRange(
                    new Categoria { Nome = "Quarto Standard", Descricao = "Conforto essencial para estadias curtas", Ativa = true },
                    new Categoria { Nome = "Suite Luxo", Descricao = "Espaço amplo com varanda e vista panorâmica", Ativa = true },
                    new Categoria { Nome = "Apartamento T1", Descricao = "Com cozinha equipada para famílias ou estadias longas", Ativa = true }
                );
                await context.SaveChangesAsync();
            }

            // 4. Criar Hotéis / Aparthotéis iniciais
            if (!await context.Hoteis.AnyAsync())
            {
                context.Hoteis.AddRange(
                    new Hotel { Nome = "MyHotel Lisboa Atlântico", Tipo = "Hotel", Estrelas = 5, Localizacao = "Lisboa", Descricao = "Hotel de 5 estrelas junto ao Tejo.", Ativo = true },
                    new Hotel { Nome = "MyApart Coimbra Centro", Tipo = "Aparthotel", Estrelas = 4, Localizacao = "Coimbra", Descricao = "Aparthotel moderno no coração de Coimbra.", Ativo = true },
                    new Hotel { Nome = "MyHotel Algarve Sol", Tipo = "Hotel", Estrelas = 4, Localizacao = "Albufeira", Descricao = "A 5 minutos da praia com piscina exterior.", Ativo = true }
                );
                await context.SaveChangesAsync();
            }

            // 5. Criar Alojamentos iniciais
            if (!await context.Alojamentos.AnyAsync())
            {
                var h1 = await context.Hoteis.FirstAsync(h => h.Localizacao == "Lisboa");
                var h2 = await context.Hoteis.FirstAsync(h => h.Localizacao == "Coimbra");
                var h3 = await context.Hoteis.FirstAsync(h => h.Localizacao == "Albufeira");

                var cStandard = await context.Categorias.FirstAsync(c => c.Nome == "Quarto Standard");
                var cSuite = await context.Categorias.FirstAsync(c => c.Nome == "Suite Luxo");
                var cT1 = await context.Categorias.FirstAsync(c => c.Nome == "Apartamento T1");

                context.Alojamentos.AddRange(
                    new Alojamento
                    {
                        Nome = "Quarto Duplo Vista Rio",
                        Descricao = "Quarto luminoso com cama king-size e vista para o rio Tejo.",
                        Caracteristicas = "Wi-Fi, AC, TV 50\", Pequeno-almoço incluído",
                        PrecoPorNoite = 140m,
                        CapacidadePessoas = 2,
                        StockDisponivel = 5,
                        Visivel = true,
                        DisponivelParaReserva = true,
                        HotelId = h1.Id,
                        CategoriaId = cStandard.Id
                    },
                    new Alojamento
                    {
                        Nome = "Suite Presidencial Tejo",
                        Descricao = "Suite exclusiva no último piso com terraço privativo.",
                        Caracteristicas = "Wi-Fi, AC, Jacuzzi, Terraço, Pequeno-almoço incluído",
                        PrecoPorNoite = 320m,
                        CapacidadePessoas = 4,
                        StockDisponivel = 2,
                        Visivel = true,
                        DisponivelParaReserva = true,
                        HotelId = h1.Id,
                        CategoriaId = cSuite.Id
                    },
                    new Alojamento
                    {
                        Nome = "Apartamento T1 Mondego",
                        Descricao = "Apartamento completo com sala e kitchenette equipada.",
                        Caracteristicas = "Wi-Fi, Cozinha, Máquina de lavar, Estacionamento",
                        PrecoPorNoite = 95m,
                        CapacidadePessoas = 3,
                        StockDisponivel = 4,
                        Visivel = true,
                        DisponivelParaReserva = true,
                        HotelId = h2.Id,
                        CategoriaId = cT1.Id
                    },
                    new Alojamento
                    {
                        Nome = "Quarto Familiar Piscina",
                        Descricao = "Ideal para férias em família com acesso direto à piscina.",
                        Caracteristicas = "Wi-Fi, AC, Varanda, Acesso Piscina",
                        PrecoPorNoite = 115m,
                        CapacidadePessoas = 4,
                        StockDisponivel = 6,
                        Visivel = true,
                        DisponivelParaReserva = true,
                        HotelId = h3.Id,
                        CategoriaId = cStandard.Id
                    }
                );
                await context.SaveChangesAsync();
            }
        }

        private static async Task CriarUtilizador(
            UserManager<ApplicationUser> userManager,
            string email, string password, string nome, string apelido, string role, string estado)
        {
            if (await userManager.FindByEmailAsync(email) != null)
                return;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Nome = nome,
                Apelido = apelido,
                Estado = estado
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);
        }
    }
}