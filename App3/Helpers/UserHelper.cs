using System.DirectoryServices.AccountManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;


namespace App3.Helpers;

public static class UserHelper
{
    public static Dictionary<string, bool> CheckDomainUsersInLocalGroups(string domainName, string[] userNames, string groupName)
    {
        Dictionary<string, bool> results = new Dictionary<string, bool>();

        try
        {
            using (PrincipalContext domainContext = new PrincipalContext(ContextType.Domain, domainName))
            {
                using (PrincipalContext localContext = new PrincipalContext(ContextType.Machine))
                {
                    using (GroupPrincipal nameofgroup = GroupPrincipal.FindByIdentity(localContext, IdentityType.SamAccountName, groupName))
                    {
                        if (nameofgroup == null)
                        {
                            Debug.WriteLine(groupName+" group not found.");
                            
                            results["GroupExists"] = false;

                            return results;
                        }
                        
                        foreach (var userName in userNames)
                        {
                            using (UserPrincipal user = UserPrincipal.FindByIdentity(domainContext, IdentityType.SamAccountName, userName))
                            {
                                if (user != null && !nameofgroup.Members.Contains(user))
                                {
                                    nameofgroup.Members.Add(user);
                                    results[userName] = true;
                                }
                                else
                                {
                                    results[userName] = false;
                                }
                            }
                        }
                        nameofgroup.Save();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking users: {ex.Message}");
            foreach (var userName in userNames)
            {
                results[userName] = false; // Add all users as false if exception occurs
            }
        }

        return results;
    }

}