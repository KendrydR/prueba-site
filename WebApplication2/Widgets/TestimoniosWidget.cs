using System;
using System.Collections.Generic;
using Telerik.Sitefinity.Mvc;
using Telerik.Sitefinity.Services;
using System.Web.Mvc;

namespace WebApplication2.Widgets
{
    [ControllerToolboxItem(
        Name = "Testimonios",
        Title = "Widget Testimonios",
        SectionName = "Widgets Personalizados",
        Description = "Muestra testimonios de clientes",
        ModuleName = "Testimonios",
        CssClass = "sfMvcViewWidgetIcon")]
    public class TestimoniosWidgetController : Controller
    {
        public ActionResult Index()
        {
            var testimonios = new List<TestimonioModel>
            {
                new TestimonioModel 
                { 
                    Id = 1,
                    Texto = "Excelente servicio, muy recomendado",
                    Autor = "Juan Pérez",
                    Cargo = "CEO"
                },
                new TestimonioModel 
                { 
                    Id = 2,
                    Texto = "Superó nuestras expectativas completamente",
                    Autor = "María García",
                    Cargo = "Directora de Marketing"
                },
                new TestimonioModel 
                { 
                    Id = 3,
                    Texto = "Profesionales y dedicados al máximo",
                    Autor = "Carlos López",
                    Cargo = "Gerente Financiero"
                }
            };

            return View(testimonios);
        }
    }

    public class TestimonioModel
    {
        public int Id { get; set; }
        public string Texto { get; set; }
        public string Autor { get; set; }
        public string Cargo { get; set; }
    }
}
