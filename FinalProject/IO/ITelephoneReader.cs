namespace FinalProject.IO;

internal interface ITelephoneReader
{
    bool CanRead(string filePath);

    ITelephone[] Read(string filePath);
}