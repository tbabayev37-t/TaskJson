using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskJson
{
     class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Website { get; set; }
        public User(int id, string name, string username, string email, string phone, string website)
        {
            Id = id;
            Name = name;
            Username = username;
            Email = email;
            Phone = phone;
            Website = website;
        }


    }
}