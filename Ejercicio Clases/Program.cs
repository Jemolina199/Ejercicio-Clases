using EjercicioClases;

Persona persona = new Persona();
persona.Nombre = "Margarita";
persona.Apellido = "Petrocceli";
persona.Edad = 19;
persona.Saludar();

Persona persona1 = new Persona();
persona1.Nombre = "Julie";
persona1.Apellido = "Caraccioli";
persona1.Edad = 29;
persona1.Saludar();

Persona persona2 = new Persona();
persona2.Nombre = "Tito";
persona2.Apellido = "Cardona";
persona2.Edad = 24;
persona2.Saludar();



Libro libro = new Libro();
libro.Titulo = "The Old Republic: Revan";
libro.Autor = "Drew Karpyshyn";
libro.AñoPublicacion = 2011;

libro.MostrarInformacion();

Libro libro1 = new Libro();
libro1.Titulo = "Star Wars: Knight Errant";
libro1.Autor = "John Jackson Miller";
libro1.AñoPublicacion = 2011;

libro1.MostrarInformacion();

Libro libro2 = new Libro();
libro2.Titulo = "Star Wars: The Clone Wars";
libro2.Autor = "Karen Traviss";
libro2.AñoPublicacion = 2008;

libro2.MostrarInformacion();

Estante estante = new Estante();
estante.NumeroEstante = 5;
estante.CapacidadMaxima = 2;
estante.LibrosEnEstante = new List<Libro> { libro, libro1, libro2 };
estante.MostrarContenido();