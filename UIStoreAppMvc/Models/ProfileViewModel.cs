using Microsoft.AspNetCore.Http;

using System.Collections.Generic;



namespace UIStoreAppMvc.Models

{

    public class ProfileViewModel

    {

        public string FullName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string UserName { get; set; }

        public string AvatarUrl { get; set; }

        public IFormFile AvatarFile { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();

        public DateTime CreatedDate { get; set; }

    }

}

