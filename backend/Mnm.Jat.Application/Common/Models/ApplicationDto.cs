using Mnm.Jat.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Common.Models
{
    public class ApplicationDto
    {
        public Guid Id { get; set; }
        public string CompanyName { get; set; }
        public string Position { get; set; }
        public string Notes { get; set; }
        public ApplicationStatus Status { get; set; }
    }
}
