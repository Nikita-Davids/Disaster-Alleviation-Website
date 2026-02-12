using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class AllocatedMoneyController : Controller
    {
        // GET action method for displaying the "AddAllocatedMoney" view
        //(The IIE, 2022)
       
        public IActionResult AddAllocatedMoney()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve active disasters' names and store them in a list (Troeslen & Japikse, 2021)
            var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
            ViewBag.ActiveDisasters = activeDisasters;

            var availableMonetary = POE.ApprMonetaryDonations
                       .OrderByDescending(d => d.Date)
                       .Select(d => d.totalmonetary)
                       .FirstOrDefault();

            //Add the lastTotalReceived value to a ViewBag
            ViewBag.AvailableMonetary = availableMonetary;
            return View();
        }

        // POST action method for handling the submission of a new monetary allocation (Troeslen & Japikse, 2021)
        //(The IIE, 2022)
        
        [HttpPost]
        public IActionResult AddAllocatedMoney(ApprAllocateMoney money)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            try
            {
                if (money.disasters == null || money.amount == 0)
                {
                    ViewBag.Error = "Please enter all fields";
                    var availableMonetary = POE.ApprMonetaryDonations
                       .OrderByDescending(d => d.Date)
                       .Select(d => d.totalmonetary)
                       .FirstOrDefault();

                    //Add the lastTotalReceived value to a ViewBag
                    ViewBag.AvailableMonetary = availableMonetary;
                    
                    var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                    ViewBag.ActiveDisasters = activeDisasters;
                    return View();
                }
                else
                {
                    // Refresh the ViewBag.ActiveDisasters here
                    var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                    ViewBag.ActiveDisasters = activeDisasters;


                    var availableMonetary = POE.ApprMonetaryDonations
                       .OrderByDescending(d => d.Date)
                       .Select(d => d.totalmonetary)
                       .FirstOrDefault();

                    //Add the lastTotalReceived value to a ViewBag
                    ViewBag.AvailableMonetary = availableMonetary;
                 

                    // Getting the last TotalReceived value from the last donation
                    var lastTotalReceived = POE.ApprMonetaryDonations
                        .OrderByDescending(d => d.Date)
                        .Select(d => d.totalmonetary)
                        .FirstOrDefault();

                    // Checking if there is enough money available for allocation
                    if (lastTotalReceived < money.amount)
                    {
                        ViewBag.Error = "Insufficient funds ";

                       
                        return View();
                    }

                    // Creating a new allocate money object and add it to the database
                    ApprAllocateMoney m = new ApprAllocateMoney()
                    {
                        disasters = money.disasters,
                        amount = money.amount
                    };
                    POE.ApprAllocateMoney.Add(m);
                    POE.SaveChanges();

                    // Updating the AllocatedMoney field in the corresponding disaster
                    var disasterToUpdate = POE.ApprDisasters.FirstOrDefault(d => d.nameOfDisaster == money.disasters && d.status == "Active");
                    if (disasterToUpdate != null)
                    {
                        disasterToUpdate.allocatedMoney += money.amount;
                        POE.SaveChanges();

                        var donationsToUpdate = POE.ApprMonetaryDonations;
                        foreach (var donation in donationsToUpdate)
                        {
                            donation.totalmonetary -= money.amount;
                        }
                        POE.SaveChanges();
                    }

                    return RedirectToAction("ViewAllocatedMoney");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                var availableMonetary = POE.ApprMonetaryDonations
                       .OrderByDescending(d => d.Date)
                       .Select(d => d.totalmonetary)
                       .FirstOrDefault();

                //Add the lastTotalReceived value to a ViewBag
                ViewBag.AvailableMonetary = availableMonetary;
                return View();
              
            }
        }

        // GET action method for displaying allocation details by ID
        public IActionResult AllocatedMoneyDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the allocation with the given ID
            ApprAllocateMoney apprmoney = POE.ApprAllocateMoney.Where(e => e.allocateMoneyID == id).Single();
            return View(apprmoney);
        }

        // POST action method for deleting an allocation (from allocation details view)
        [HttpPost]
        public IActionResult AllocatedMoneyDetails(ApprAllocateMoney mo)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the allocation and save changes
            POE.Remove(mo);
            POE.SaveChanges();

            // Redirect to the "ViewAllocatedMoney" action in the "AllocatedMoney" controller
            return RedirectToAction("ViewAllocatedMoney", "AllocatedMoney");
        }

        // GET action method for displaying a list of allocated money
        public IActionResult ViewAllocatedMoney()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            var availableMonetary = POE.ApprMonetaryDonations
                         .OrderByDescending(d => d.Date)
                         .Select(d => d.totalmonetary)
                         .FirstOrDefault();

            //Add the lastTotalReceived value to a ViewBag
            ViewBag.AvailableMonetary = availableMonetary;
           
            return View(POE.ApprAllocateMoney);
        }
    }
}
