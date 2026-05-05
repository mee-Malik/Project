using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectDb.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название проекта обязательно")]
        [StringLength(500)]
        public string Name { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Приоритет должен быть положительным числом")]
        public int Priority { get; set; }

        [Required(ErrorMessage = "Название компании-заказчика обязательно")]
        [StringLength(300)]
        public string CustomerCompanyName { get; set; }

        [Required(ErrorMessage = "Название компании-исполнителя обязательно")]
        [StringLength(300)]
        public string ContractorCompanyName { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать руководителя")]
        public int ManagerId { get; set; }

        [ForeignKey("ManagerId")]
        [ValidateNever]   
        public Employee Manager { get; set; }

      
        public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}