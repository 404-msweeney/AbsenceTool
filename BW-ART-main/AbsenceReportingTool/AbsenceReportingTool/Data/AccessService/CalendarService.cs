using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Graph;
using System.IO;
using Microsoft.Identity.Web;
using Microsoft.Extensions.Logging;
using Azure.Identity;
using Microsoft.Graph.ExternalConnectors;
using System.Data;

namespace AbsenceReportingTool.Data.AccessService
{

    public interface ICalendarService
    {
        Task CreateEventAsync(string ESubject, DateTime EStart, DateTime EEnd, string AbsID);
        Task<Event> GetEventAsync(string EAbsID);
        Task DeleteEventAsync(string EID);

    }

    //[AuthorizeForScopes(Scopes = new[] { "Calendars.ReadWrite.Shared" })]
    public class CalendarService: ICalendarService
    {
        private readonly ILogger<CalendarService> _logger;
        private readonly GraphServiceClient GSC;
        private readonly IConfiguration _config;

        public CalendarService(IConfiguration configuration)
        {
            _config = configuration;
        }

        public async Task CreateEventAsync(string ESubject, DateTime EStart, DateTime EEnd, string AbsID)
        {
            var credentials = new ClientSecretCredential(
                _config["AzureAD:TenantId"],
                _config["AzureAD:ClientId"],
                _config["AzureAD:ClientSecret"],
                new TokenCredentialOptions { AuthorityHost = AzureAuthorityHosts.AzurePublicCloud });

            GraphServiceClient GSC = new GraphServiceClient(credentials);

            var requestBody = new Event
            {
                Subject = ESubject,
                Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = ("Art Absence: " + AbsID),
                },
                Start = new DateTimeTimeZone
                {
                    DateTime = EStart.Date.ToString(),
                    TimeZone = TimeZoneInfo.Local.Id,
                },
                End = new DateTimeTimeZone
                {
                    DateTime = EEnd.Date.ToString(),
                    TimeZone = TimeZoneInfo.Local.Id,
                },
                Location = new Location
                {
                    DisplayName = ("Art Absence: "+AbsID),
                },
                IsAllDay = true,
            };

            if (false)
            {
                var result = await GSC.Users["feb112b6-2e34-4b93-ad45-242ae4bccb7e"].Events.Request().AddAsync(requestBody);
            }
        }

        public async Task<Event> GetEventAsync(string EAbsID)
        {
            var credentials = new ClientSecretCredential(
                _config["AzureAD:TenantId"],
                _config["AzureAD:ClientId"],
                _config["AzureAD:ClientSecret"],
                new TokenCredentialOptions { AuthorityHost = AzureAuthorityHosts.AzurePublicCloud });

            GraphServiceClient GSC = new GraphServiceClient(credentials);


            var result = await GSC.Users["feb112b6-2e34-4b93-ad45-242ae4bccb7e"].Events.Request().GetAsync();
            //var result = await GSC.Users[_config["ICTDaily:UserObjectId"]].Events.Request().GetAsync();

            do
            {
                foreach (var e in result.CurrentPage)
                {
                    if (e.Location.DisplayName == ("Art Absence: "+EAbsID))
                    {
                        //e is the target Event
                        return e;
                    }
                }
            } while (result.NextPageRequest != null && (result = result.NextPageRequest.GetAsync().Result).Count > 0);
            return null;
        }

        public async Task DeleteEventAsync(string EID)
        {
            var credentials = new ClientSecretCredential(
                _config["AzureAD:TenantId"],
                _config["AzureAD:ClientId"],
                _config["AzureAD:ClientSecret"],
                new TokenCredentialOptions { AuthorityHost = AzureAuthorityHosts.AzurePublicCloud });

            GraphServiceClient GSC = new GraphServiceClient(credentials);

            if (false)
            {
                await GSC.Users["feb112b6-2e34-4b93-ad45-242ae4bccb7e"].Events[EID].Request().DeleteAsync();
            }
        }
    }
}
