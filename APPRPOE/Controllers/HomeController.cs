using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace APPRPOE.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult Gallery()
        {
            return View();
        }
        public IActionResult MoreInfo()
        {

            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            // Retrieve a list of active disasters
            List<ApprDisaster> activeDisasters = POE.ApprDisasters
                    .Where(d => d.status == "Active")
                    .ToList();

                // Create a list to store the allocated goods for each active disaster
                List<string> allocatedGoodsList = new List<string>();

                // Retrieve allocated goods for each active disaster
                foreach (var disaster in activeDisasters)
                {
                    allocatedGoodsList.Add(disaster.allocatedGoods);
                }

                decimal totalAmount = POE.ApprMonetaryDonations.Sum(d => d.Amount); // Replace with your actual table and column names
                int numberOfItems = POE.ApprGoodsDonations.Count(); // Replace with your actual table name
                int allocateMoney = POE.ApprDisasters.Sum(d => d.allocatedMoney);

                ViewBag.TotalAmount = totalAmount;
                ViewBag.NumberOfItems = numberOfItems;
                ViewBag.AllocateMoney = allocateMoney;
                ViewBag.ActiveDisasters = activeDisasters;
                ViewBag.AllocatedGoodsList = allocatedGoodsList; // Pass the allocated goods list to the view

                return View();
            }
        }


    }

