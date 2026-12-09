using PurinPudding.API.Models;

namespace PurinPudding.API.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext contexto)
    {
        if (!contexto.Categorias.Any())
        {
            var categorias = new List<Categoria>
            {
                new() { Nombre = "Cafés y bebidas", Orden = 1 },
                new() { Nombre = "Postres", Orden = 2 },
                new() { Nombre = "Platos fuertes", Orden = 3 },
                new() { Nombre = "Combos", Orden = 4 }
            };

            contexto.Categorias.AddRange(categorias);
            contexto.SaveChanges();
        }

        if (!contexto.Productos.Any())
        {
            var categoriasPorNombre = contexto.Categorias.ToDictionary(c => c.Nombre, c => c.Id);

            var productos = new List<Producto>
            {
                new()
                {
                    Nombre = "Purin caramel pudding",
                    CategoriaId = categoriasPorNombre["Postres"],
                    Etiqueta = "EL FAVORITO",
                    Precio = 95m,
                    Destacado = true,
                    Disponible = true,
                    DescripcionCorta = "Caramelo, vainilla y una carita irresistible.",
                    DescripcionLarga = "Un pudín de vainilla suave y cremoso, con caramelo casero y una boina de chocolate. Tan adorable como delicioso.",
                    DatoDulce = "El nombre de Pompompurin está inspirado en el pudín de caramelo japonés. Este es nuestro homenaje más rico.",
                    Alergenos = "Contiene leche y huevo. Puede contener trazas de nueces.",
                    ImagenUrl = "assets/img/purin-caramel-pudding.jpg",
                    Extras = new List<ExtraProducto>
                    {
                        new() { Nombre = "Sin extra", PrecioAdicional = 0m },
                        new() { Nombre = "Fresas", PrecioAdicional = 15m },
                        new() { Nombre = "Crema", PrecioAdicional = 10m }
                    }
                },
                new()
                {
                    Nombre = "Purin latte",
                    CategoriaId = categoriasPorNombre["Cafés y bebidas"],
                    Etiqueta = "CAFÉ CON ABRAZO",
                    Precio = 85m,
                    Destacado = true,
                    Disponible = true,
                    DescripcionCorta = "Doble espresso y leche con arte de Pompompurin.",
                    DescripcionLarga = "Espresso doble recién molido combinado con leche vaporizada sedosa y un adorable arte latte inspirado en Pompompurin.",
                    DatoDulce = "Nuestro blend tostado en notas de caramelo y avellana combina perfecto con la textura cremosa de la espuma.",
                    Alergenos = "Contiene leche (opcional vegetal).",
                    ImagenUrl = "assets/img/purin-latte.jpg",
                    Extras = new List<ExtraProducto>
                    {
                        new() { Nombre = "Leche entera", PrecioAdicional = 0m },
                        new() { Nombre = "Leche de avena", PrecioAdicional = 12m },
                        new() { Nombre = "Shot extra", PrecioAdicional = 15m }
                    }
                },
                new()
                {
                    Nombre = "Omurice de la casa",
                    CategoriaId = categoriasPorNombre["Platos fuertes"],
                    Etiqueta = "ALGO SALADITO",
                    Precio = 185m,
                    Destacado = true,
                    Disponible = true,
                    DescripcionCorta = "Omelette de arroz con nuestro curry japonés.",
                    DescripcionLarga = "Arroz sazonado estilo japonés envuelto en un suave omelette dorado, bañado con nuestro curry casero especiado.",
                    DatoDulce = "Un clásico de los cafés temáticos en Tokio, servido bien calientito y con decoración especial de la casa.",
                    Alergenos = "Contiene huevo. Puede contener trazas de soya y gluten.",
                    ImagenUrl = "assets/img/omurice.jpg",
                    Extras = new List<ExtraProducto>
                    {
                        new() { Nombre = "Sin extra", PrecioAdicional = 0m },
                        new() { Nombre = "Queso derretido", PrecioAdicional = 20m }
                    }
                },
                new()
                {
                    Nombre = "Matcha de Kioto",
                    CategoriaId = categoriasPorNombre["Cafés y bebidas"],
                    Etiqueta = "UN CLÁSICO JAPONÉS",
                    Precio = 90m,
                    Destacado = false,
                    Disponible = true,
                    DescripcionCorta = "Matcha ceremonial, leche y mucho equilibrio.",
                    DescripcionLarga = "Té verde matcha ceremonial batido a mano con agua tibia y servido sobre leche cremosa, frío o caliente.",
                    DatoDulce = "El verde suave del matcha refleja la calma de una tarde tranquila en el jardín de Purin.",
                    Alergenos = "Contiene leche (opcional vegetal).",
                    ImagenUrl = "assets/img/matcha-kioto.jpg",
                    Extras = new List<ExtraProducto>
                    {
                        new() { Nombre = "Leche entera", PrecioAdicional = 0m },
                        new() { Nombre = "Leche vegetal", PrecioAdicional = 12m }
                    }
                },
                new()
                {
                    Nombre = "Ichigo sando",
                    CategoriaId = categoriasPorNombre["Postres"],
                    Etiqueta = "DULCE Y FRESQUITO",
                    Precio = 110m,
                    Destacado = false,
                    Disponible = true,
                    DescripcionCorta = "Fresas frescas y crema en pan esponjoso.",
                    DescripcionLarga = "Sándwich japonés dulce preparado con pan shokupan ultra suave, crema chantilly ligera y fresas frescas seleccionadas.",
                    DatoDulce = "El corte en diagonal revela una flor de fresa escondida en cada rebanada.",
                    Alergenos = "Contiene gluten, leche y huevo.",
                    ImagenUrl = "assets/img/ichigo-sando.jpg",
                    Extras = new List<ExtraProducto>
                    {
                        new() { Nombre = "Sin extra", PrecioAdicional = 0m },
                        new() { Nombre = "Crema extra", PrecioAdicional = 10m }
                    }
                },
                new()
                {
                    Nombre = "Purin pudding & latte",
                    CategoriaId = categoriasPorNombre["Combos"],
                    Etiqueta = "EL DÚO MÁS BONITO",
                    Precio = 170m,
                    Destacado = false,
                    Disponible = true,
                    DescripcionCorta = "Tu dúo favorito para una tarde sin prisas.",
                    DescripcionLarga = "La combinación perfecta de nuestro Purin caramel pudding clásico acompañado de un Purin latte recién preparado.",
                    DatoDulce = "Nuestro combo consentido para compartir o disfrutar una pausa dulce completa con precio especial.",
                    Alergenos = "Contiene leche y huevo. Puede contener trazas de nueces.",
                    ImagenUrl = "assets/img/purin-combo.jpg",
                    Extras = new List<ExtraProducto>
                    {
                        new() { Nombre = "Sin extra", PrecioAdicional = 0m },
                        new() { Nombre = "Leche vegetal", PrecioAdicional = 12m }
                    }
                }
            };

            contexto.Productos.AddRange(productos);
            contexto.SaveChanges();
        }

        if (!contexto.Usuarios.Any(u => u.Correo == "admin@purinpuding.cafe"))
        {
            var admin = new Usuario
            {
                Nombre = "Administrador",
                Correo = "admin@purinpuding.cafe",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Purin2026!"),
                Rol = "Admin"
            };

            contexto.Usuarios.Add(admin);
            contexto.SaveChanges();
        }
    }
}
