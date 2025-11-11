using DTx.Base.Common.Misc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using R2UT.IoT.Manager.Constants;
using R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys.Interfaces;

namespace R2UT.IoT.Manager.Auth;

public class ConfigureJwtBearerOptions(
    IConfiguration configuration,
    IPublicKeysRetriever publicKeysRetriever)
    : IConfigureNamedOptions<JwtBearerOptions>
{
    private readonly IConfiguration _configuration = configuration;
    private readonly IPublicKeysRetriever _publicKeysRetriever = publicKeysRetriever;

    private string BaseUrl =>
        _configuration.GetSettingsFrom<GlobalConfiguration, string>(x => x.BaseUrl)!;

    private string Issuer => BaseUrl
        + _configuration.GetSettingsFrom<AuthServer, string>(x => x.PartialIssuer);

    private string CertsEndpoint =>
        _configuration.GetSettingsFrom<AuthServer, string>(x => x.CertsEndpoint)!;

    public void Configure(JwtBearerOptions opts)
    {
        var validationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = true,
            LogValidationExceptions = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            NameClaimType = "preferred_username",
            RoleClaimType = "role",
            IssuerValidator = (string token, SecurityToken securityToken, TokenValidationParameters validationParameters) => Issuer,
            IssuerSigningKeyResolver = (string token, SecurityToken securityToken, string kid, TokenValidationParameters validationParameters) =>
                _publicKeysRetriever.GetPublicKeys(BaseUrl, CertsEndpoint)
        };

        opts.SaveToken = true;
        opts.RequireHttpsMetadata = false;
        opts.TokenValidationParameters = validationParameters;
    }

    public void Configure(string? name, JwtBearerOptions options)
    {
        Configure(options);
    }
}