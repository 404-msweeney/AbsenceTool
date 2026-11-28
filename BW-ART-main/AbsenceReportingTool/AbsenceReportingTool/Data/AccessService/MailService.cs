using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using AbsenceReportinTool.Data.Models;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

namespace AbsenceReportingTool.Data.AccessService
{

    public interface IMailService
    {
        Task SendEmailAsync(string ToEmail, string CCEmails, string Subject, string HTMLBody);
        
    }

    public class MailService : IMailService
    {
        
        private readonly IConfiguration _config;
        private readonly MailSettings _mailConfig;

        public MailService(IConfiguration configuration)
        {
            //_mailConfig = mailConfig;
            _config = configuration;
        }

        public async Task SendEmailAsync(string ToEmail, string CCEmails, string Subject, string HTMLBody)
        {
            var CcRec = new List<Recipient>();

            foreach (string mail in CCEmails.Split(','))
            {
                CcRec.Add(new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = mail
                    }
                });
            }

            // DEV EXPERIENCE: Loading the secrets from the secrets.json file. 
            // To run this project, ensure you have this file. Please see the reference blog post for instructions: https://zimmergren.net/sending-e-mails-using-microsoft-graph-using-dotnet
            /*var config = new ConfigurationBuilder()
                 .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                 .AddUserSecrets<Program>()
                 .Build();*/

            //
            // NUGET: Azure.Identity
            //

            // Define your credentials based on the created app and user details.
            // Specify the options. In most cases we're running the Azure Public Cloud.
            var credentials = new ClientSecretCredential(
                _config["AzureAD:TenantId"],
                _config["AzureAD:ClientId"],
                _config["AzureAD:ClientSecret"],
                new TokenCredentialOptions { AuthorityHost = AzureAuthorityHosts.AzurePublicCloud });

            // 
            // NUGET: Microsoft.Graph
            //

            // Define our new Microsoft Graph client.
            // Use the credentials we specified above.
            GraphServiceClient graphServiceClient = new GraphServiceClient(credentials);

            var subject = Subject;
            var body = HTMLBody;
            User myMail = await graphServiceClient.Users[_config["GraphMail:UserObjectId"]].Request().GetAsync();
            body = body + "<br/><br/><a href=\"https://bw-art.bwdsb.on.ca/\" target=\"_blank\">Absence Reporting Tool (Employee View)</a>" + "<br/><a href =\"https://bw-art.bwdsb.on.ca/absadmin\" target=\"_blank\">Absence Reporting Tool (Admin View)</a>";
            // Define a simple e-mail message.
            var message = new Message
            {
                Subject = subject,
                Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = body
                },
                From = new Recipient { EmailAddress = new EmailAddress { Address = myMail.Mail } }
                ,
                ToRecipients = new List<Recipient>()
                {
                    new Recipient { EmailAddress = new EmailAddress { Address = ToEmail } }
                },
                CcRecipients = CcRec
            };

            // Send mail as the given user. 
            await graphServiceClient
                .Users[_config["GraphMail:UserObjectId"]]
                .SendMail(message, true)
                .Request()
                .PostAsync();
        }
    }
}
