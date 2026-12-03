namespace ParaTrackDto.Types;

public class MediaStorageModel
{
    public MediaStorageType StorageType { get; set; } = MediaStorageType.SqlServer;

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Based on each StorageType, this means a different thing:
    /// 
    ///     SharedFolder
    ///         the SharedFolder path that all servers have access to. This could include subfolder(s)
    ///         FileName: The name of the file in the path
    ///         
    ///     SqlServer
    ///         The RowId of the stored record, unique per file (Guid toString)
    ///         FileName: empty
    ///         
    ///     DirectUrl
    ///         The full URL of the file.
    ///         FileName: empty
    ///         No need for ContentType in this case!
    ///         
    ///     AzureStorage
    ///         the Azure Blob Container name
    ///         FileName: the name of the file inside the blob container
    ///         
    ///     AmazonS3
    ///         Not supported yet
    /// </summary>
    public string? StoragePath { get; set; }
}
