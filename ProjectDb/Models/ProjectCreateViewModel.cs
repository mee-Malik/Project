using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectDb.Models
{
    public class ProjectCreateViewModel
    {
        // Шаг 1
        [Required(ErrorMessage = "Название проекта обязательно")]
        [StringLength(500)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Дата начала обязательна")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Дата окончания обязательна")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Приоритет должен быть положительным числом")]
        public int Priority { get; set; }

        // Шаг 2
        [Required(ErrorMessage = "Название компании-заказчика обязательно")]
        [StringLength(300)]
        public string CustomerCompanyName { get; set; }

        [Required(ErrorMessage = "Название компании-исполнителя обязательно")]
        [StringLength(300)]
        public string ContractorCompanyName { get; set; }

        // Шаг 3: Director
        [Required(ErrorMessage = "Необходимо выбрать руководителя")]
        public int? ManagerId { get; set; }

        // Шаг 4: performers (comma-separated line with ID)
        public string ExecutorIds { get; set; } = "";

        // Шаг 5: documents (line with ID separated by commas)
        public string DocumentIds { get; set; } = "";
    }
}