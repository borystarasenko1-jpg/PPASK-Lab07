using BuildingControl.Web.Models;
using BuildingControl.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BuildingControl.Web.Controllers
{
    public class SchemeController : Controller
    {
        private readonly SchemeConfigService _scheme;
        private readonly LiveValuesCache _cache;

        public SchemeController(SchemeConfigService scheme, LiveValuesCache cache)
        {
            _scheme = scheme;
            _cache = cache;
        }

        public IActionResult Index()
        {
            IReadOnlyList<SensorView> sensors = _scheme.GetSensors();
            return View(sensors);
        }

        [HttpGet]
        public IActionResult Current()
        {
            return Json(_cache.GetAll());
        }
    }
}
