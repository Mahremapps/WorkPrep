using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App3.Helpers;

namespace App3.Tasks
{
    public class CorrectECTask
    {
        private readonly string _apiBaseUrl;
        private readonly string _authToken;

        public CorrectECTask(string apiBaseUrl, string authToken) // Add parameters to constructor
        {
            _apiBaseUrl = apiBaseUrl;
            _authToken = authToken;
        }

        public async Task<PowerShellResult> RunAsync()
        {
            string script = $@"$url = ""{_apiBaseUrl}/requests//tasks""
    $technician_key = @{{ authtoken = '{_authToken}'; accept = 'application`/{{vnd.manageengine.sdp.v3+json}} }}
    $input_data = @'
    {{
        ""task"": {{
            ""description"": ""Hello description"",
            ""title"": ""Task adding through API"",
            ""group"": {{
                ""site"": {{
                    name = 'Hazar - Onshore',
                    ""id"": ""606""
                }},
                ""name"": ""Systems Infrastructure Group"",
                ""id"": ""2137""
            }},
            ""owner"": {{
                ""id"": 9
            }},
            ""priority"": {{
                ""color"": ""#ff6600"",
                ""name"": ""3.Medium"",
                ""id"": ""3""
            }},
            ""status"": {{
                ""id"": ""1""
            }},
            ""site"": {{
                ""name"": ""Hazar - Onshore"",
                ""id"": ""606""
            }}
        }}
    }}'@
    $data = @{{'input_data' = $input_data}}
    $response = Invoke-RestMethod -Uri $url -Method post -Body $data -Headers $technician_key -ContentType ""application/x-www-form-urlencoded""
    $response | ConvertTo-Json | Out-String 
";

            return await PowerShellHelper.RunPowerShellCommandAsync(script); // Pass the script to PowerShellHelper
        }
    }
}