using ASP_HW7.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ASP_HW7.Models
{
    public class Participant
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public ICollection<EventParticipant> EventParticipants { get; set; } = new List<EventParticipant>();
    }
}