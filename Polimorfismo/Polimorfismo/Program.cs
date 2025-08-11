using Polimorfismo.Musica;

InstrumentoMusical[] Instrumentos =
{
    new Violao(),
    new Piano(),
    new Tambor(),
    new InstrumentoMusical(),
};

foreach (var instrument in Instrumentos)
{
    instrument.Tocar();
}