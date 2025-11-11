namespace DAE.IoT.Integration.Tests.Constants;

public class ErrorsDescriptions
{
    public const string Unauthorized = "User is not authenticated.";

    public const string Forbidden = "User does not have permission to handle this request.";

    public static string ForbiddenInDitto(string thingId) =>
        $"The Thing with ID '{thingId}' could not be deleted as the requester had insufficient permissions ( WRITE on root resource is required).";

    public static string ForbiddenToDeleteThingInDitto(string thingId) =>
        $"The Thing with ID '{thingId}' could not be deleted as the requester had insufficient permissions ( WRITE on root resource is required). Check if the ID of your requested Thing was correct and you have sufficient permissions.";
            
    public static string ForbiddenToModifyThingInDitto(string thingId) =>
        $"The Thing with ID '{thingId}' could not be modified as the requester had insufficient permissions (WRITE is required).";

    public const string UnauthorizedInDitto = "No applicable authentication provider was found!";

    public const string AuthenticationProviderUnavailable = "The authentication provider is not available.";
}