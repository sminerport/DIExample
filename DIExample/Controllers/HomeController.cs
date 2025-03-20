using Microsoft.AspNetCore.Mvc;
using Autofac;

using ServiceContracts;

namespace DIExample.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICitiesService _citiesService1;
        private readonly ICitiesService _citiesService2;
        private readonly ICitiesService _citiesService3;
        private readonly ILifetimeScope _serviceScopeFactory;

        public HomeController(ICitiesService citiesService,
                              ICitiesService citiesService2,
                              ICitiesService citiesService3,
                              ILifetimeScope serviceScopeFactory)
        {
            _citiesService1 = citiesService;
            _citiesService2 = citiesService2;
            _citiesService3 = citiesService3;
            _serviceScopeFactory = serviceScopeFactory;
        }

        [Route("/")]
        public IActionResult Index()
        {
            List<string> cities = _citiesService1.GetCities();

            ViewBag.InstanceId_CitiesService_1 = _citiesService1.ServiceInstanceId;
            ViewBag.InstanceId_CitiesService_2 = _citiesService2.ServiceInstanceId;
            ViewBag.InstanceId_CitiesService_3 = _citiesService3.ServiceInstanceId;

            using (ILifetimeScope scope = _serviceScopeFactory.BeginLifetimeScope())
            {
                // Inject CitiesService
                ICitiesService citiesService = scope.Resolve<ICitiesService>();

                ViewBag.InstanceId_CitiesService_InScope = citiesService.ServiceInstanceId;
            } // end of scope; it calls CitiesServices.Dispose()

            return View(cities);
        }
    }
}