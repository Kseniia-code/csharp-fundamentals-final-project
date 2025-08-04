namespace FinalProject.IO;

internal interface ITelephoneWriter
{
    void Write(List<ITelephone> telephones, string filePath);
}
