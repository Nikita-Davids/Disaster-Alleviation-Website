using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class AllocateInventoryController : Controller
    {
        // GET action method for displaying the "AddAllocatedInventory" view
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult AddAllocatedInventory()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve active disasters' names and store them in a list (Troeslen & Japikse, 2021)
            var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
            ViewBag.ActiveDisasters = activeDisasters;

            // Retrieve goods inventory and create SelectListItem objects (Troeslen & Japikse, 2021)
            List<SelectListItem> goodsInventory = POE.ApprInventory
                .Select(c => new SelectListItem
                {
                    Value = c.goodsInventory,
                    Text = c.goodsInventory
                })
                .ToList();

            // Passing the list of inventory to the view using ViewBag (Troeslen & Japikse, 2021)
            //(The IIE, 2022)
            //(Troeslen & Japikse, 2021)
            ViewBag.GoodsInventory = goodsInventory;

            return View();
        }


        // POST action method for handling the submission of a new inventory allocation

        [HttpPost]
        public IActionResult AddAllocatedInventory(ApprAllocateInventory allinventory)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    using (APPRPOENikitaContext POE = new APPRPOENikitaContext())
                    {
                        // Check if required fields are empty
                        if (string.IsNullOrEmpty(allinventory.goodsInventory) || allinventory.allocateKg == 0 || string.IsNullOrEmpty(allinventory.disasters))
                        {
                            ViewBag.Error = "Please enter all fields";
                            // Retrieve active disasters' names and store them in a list (Troeslen & Japikse, 2021)
                            var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                            ViewBag.ActiveDisasters = activeDisasters;

                            // Retrieve goods inventory and create SelectListItem objects (Troeslen & Japikse, 2021)
                            List<SelectListItem> goodsInventory = POE.ApprInventory
                                .Select(c => new SelectListItem
                                {
                                    Value = c.goodsInventory,
                                    Text = c.goodsInventory
                                })
                                .ToList();
                            return View();
                        }

                        // Find the total available kg for the selected goods in the inventory
                        var totalAvailableKg = POE.ApprInventory
                            .Where(i => i.goodsInventory == allinventory.goodsInventory)
                            .Sum(i => i.kg);

                        if (totalAvailableKg < allinventory.allocateKg)
                        {
                            ViewBag.Error = "Not enough kg to allocate to a disaster";
                            // Retrieve active disasters' names and store them in a list (Troeslen & Japikse, 2021)
                            var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                            ViewBag.ActiveDisasters = activeDisasters;

                            // Retrieve goods inventory and create SelectListItem objects (Troeslen & Japikse, 2021)
                            List<SelectListItem> goodsInventory = POE.ApprInventory
                                .Select(c => new SelectListItem
                                {
                                    Value = c.goodsInventory,
                                    Text = c.goodsInventory
                                })
                                .ToList();
                            return View();
                        }

                        // Create a new inventory allocation object
                        ApprAllocateInventory a = new ApprAllocateInventory()
                        {
                            goodsInventory = allinventory.goodsInventory,
                            allocateKg = allinventory.allocateKg,
                            disasters = allinventory.disasters
                        };

                        // Deduct the allocated kg from the inventory
                        var inventoryItems = POE.ApprInventory
                            .Where(i => i.goodsInventory == allinventory.goodsInventory)
                            .OrderBy(i => i.inventoryID)
                            .ToList();

                        foreach (var item in inventoryItems)
                        {
                            if (allinventory.allocateKg > 0)
                            {
                                var amountToDeduct = Math.Min(item.kg, allinventory.allocateKg);
                                item.kg -= amountToDeduct;
                                allinventory.allocateKg -= amountToDeduct;
                            }
                        }

                        // Add the inventory allocation to the context
                        POE.ApprAllocateInventory.Add(a);

                        // Save changes to the context
                        POE.SaveChanges();

                        // Redirect to the "ViewAllocatedInventory" action if everything is successful
                        return RedirectToAction("ViewAllocatedInventory");
                    }
                }
            }
            catch (Exception ex)
            {
                APPRPOENikitaContext POE = new APPRPOENikitaContext();
                // Handle any exceptions that may occur during the process
                ViewBag.Error = "An error occurred: " + ex.Message;
                // Retrieve active disasters' names and store them in a list (Troeslen & Japikse, 2021)
                var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                ViewBag.ActiveDisasters = activeDisasters;

                // Retrieve goods inventory and create SelectListItem objects (Troeslen & Japikse, 2021)
                List<SelectListItem> goodsInventory = POE.ApprInventory
                    .Select(c => new SelectListItem
                    {
                        Value = c.goodsInventory,
                        Text = c.goodsInventory
                    })
                    .ToList();
            }

            // If there's an error or exception, return to the same view
            return View();
        }






        // GET action method for displaying allocation details by ID
        public IActionResult AllocatedInventoryDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the allocation with the given ID
            ApprAllocateInventory apprAllocateInventory = POE.ApprAllocateInventory.Where(e => e.allocateinventoryID == id).Single();
            return View(apprAllocateInventory);
        }

        // POST action method for deleting an inventory allocation (from allocation details view)
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult AllocatedInventoryDetails(ApprAllocateInventory allinventory)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the inventory allocation and save changes
            POE.Remove(allinventory);
            POE.SaveChanges();

            // Redirect to the "ViewAllocatedInventory" action in the "AllocateInventory" controller
            return RedirectToAction("ViewAllocatedInventory", "AllocateInventory");
        }

        // GET action method for displaying a list of allocated inventory
        public IActionResult ViewAllocatedInventory()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Return the view with a list of ApprAllocateInventory from the database
            return View(POE.ApprAllocateInventory);
        }

        // GET action method for displaying the confirmation page before deleting an allocated inventory
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult DeleteAllocatedInventory(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the inventory allocation with the given ID
            ApprAllocateInventory ApprAllocateInventorys = POE.ApprAllocateInventory.Where(e => e.allocateinventoryID == id).Single();
            return View(ApprAllocateInventorys);
        }

        // POST action method for deleting an allocated inventory
        [HttpPost]
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult DeleteAllocatedInventory(ApprAllocateInventory m)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the inventory allocation and save changes
            POE.Remove(m);
            POE.SaveChanges();

            // Redirect to the "ViewAllocatedInventory" action in the "AllocateInventory" controller
            return RedirectToAction("ViewAllocatedInventory", "AllocateInventory");
        }
    }
}
