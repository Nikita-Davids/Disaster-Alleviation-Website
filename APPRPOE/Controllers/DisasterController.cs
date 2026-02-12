using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class DisasterController : Controller
    {
        // GET action method for displaying the "AddDisaster" view
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult AddDisaster()
        {
            return View();
        }

        // POST action method for adding a new disaster
        [HttpPost]
        public IActionResult AddDisaster(ApprDisaster d)
        {
            try
            {
                // Check if required fields are empty
                if (d.StartDate == null || d.EndDate == null || d.nameOfDisaster == "" || d.status == "" || d.Description == "")
                {
                    ViewBag.Error = "Please enter all fields before adding a Disaster";
                    return View();
                }
                else
                {
                    // Set default values for status, allocatedGoods, and allocatedMoney
                    d.status = "Active";
                    d.allocatedGoods = "None";
                    d.allocatedMoney = 0;

                    // Create an instance of the database context
                    APPRPOENikitaContext POE = new APPRPOENikitaContext();

                    // Add the new disaster to the database and save changes
                    POE.ApprDisasters.Add(d);
                    POE.SaveChanges();

                    // Redirect to the "ViewDisaster" action in the "Disaster" controller
                    return RedirectToAction("ViewDisaster", "Disaster");
                }
            }
            catch
            {
                ViewBag.Error = "Disaster is already found";
                return View();
            }
        }

        // Action method for displaying the "UpdateDisaster" view
        //(Troeslen & Japikse, 2021)
        public IActionResult UpdateDisaster(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the disaster with the given ID
            ApprDisaster apprdisaster = POE.ApprDisasters.Where(e => e.DisasterId == id).Single();
            return View(apprdisaster);
        }

        // HTTP POST action method for updating a disaster
        [HttpPost]
        public IActionResult UpdateDisaster(ApprDisaster d)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Update the disaster and save changes
            POE.Update(d);
            POE.SaveChanges();

            // Redirect to the "ViewDisaster" action in the "Disaster" controller
            return RedirectToAction("ViewDisaster", "Disaster");
        }

        // Action method for displaying the list of disasters
        //(Troeslen & Japikse, 2021)
        public IActionResult ViewDisaster()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Return the view with a list of ApprDisasters from the database
            return View(POE.ApprDisasters);
        }

        // Action method for displaying disaster details
        public IActionResult DisasterDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the disaster with the given ID
            ApprDisaster apprdisaster = POE.ApprDisasters.Where(e => e.DisasterId == id).Single();
            return View(apprdisaster);
        }

        // HTTP POST action method for deleting a disaster (from disaster details view)
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult DisasterDetails(ApprDisaster d)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the disaster and save changes
            POE.Remove(d);
            POE.SaveChanges();

            // Redirect to the "ViewDisaster" action in the "Disaster" controller
            return RedirectToAction("ViewDisaster", "Disaster");
        }

        // Action method for displaying the "DeleteDisaster" view
        //(Troeslen & Japikse, 2021)
        public IActionResult DeleteDisaster(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the disaster with the given ID
            ApprDisaster ApprDisasters = POE.ApprDisasters.Where(e => e.DisasterId == id).Single();
            return View(ApprDisasters);
        }

        // HTTP POST action method for deleting a disaster
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult DeleteDisaster(ApprDisaster d)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the disaster and save changes
            POE.Remove(d);
            POE.SaveChanges();

            // Redirect to the "ViewDisaster" action in the "Disaster" controller
            return RedirectToAction("ViewDisaster", "Disaster");
        }
    }
}
