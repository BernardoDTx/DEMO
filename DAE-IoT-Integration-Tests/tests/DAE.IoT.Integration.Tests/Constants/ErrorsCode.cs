namespace DAE.IoT.Integration.Tests.Constants;

public class ErrorsCode
{
    public const string NotFoundInManager = "not_found";

    public const string NotFoundInDitto = "things:thing.notfound";

    public const string Unauthorized = "unauthorized";

    public const string Forbidden = "forbidden";

    public const string ForbiddenInDitto = "things:thing.notdeletable";
    
    public const string ForbiddenInManager = ".Forbidden";

    public const string ForbiddenToModifyThingInDitto = "things:thing.notmodifiable";
        
    public const string UnauthorizedInDitto = "gateway:authentication.failed";
}