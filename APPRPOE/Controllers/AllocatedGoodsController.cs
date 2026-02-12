using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class AllocatedGoodsController : Controller
    {
        // GET action method for displaying the "AddAllocatedGoods" view
        //(Troeslen & Japikse, 2021)
        //(W3schools,2023)
        //(The IIE, 2022)
        public IActionResult AddAllocatedGoods()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve active disasters' names and store them in a list (Troeslen & Japikse, 2021)
            var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
            ViewBag.ActiveDisasters = activeDisasters;

            // Retrieve a list of goods from the database and create SelectListItem objects
            List<SelectListItem> goods = POE.ApprGoodsDonations
                .Select(c => new SelectListItem
                {
                    Value = c.nameOfGoods,
                    Text = c.nameOfGoods
                })
                .ToList();

            // Pass the list of goods to the view using ViewBag (Troeslen & Japikse, 2021)
            ViewBag.Goods = goods;

            return View();
        }

        // POST action method for handling the submission of a new goods allocation (Troeslen & Japikse, 2021)
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult AddAllocatedGoods(ApprAllocateGoods ag)
        {
            try
            {
                // Create an instance of the database context
                APPRPOENikitaContext POE = new APPRPOENikitaContext();

                if (ag.disasters == null || ag.goods == null)
                {
                    ViewBag.Error = "Please enter all fields";

                    // Retrieve active disasters' names and store them in a list
                    var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                    ViewBag.ActiveDisasters = activeDisasters;

                    // Retrieve a list of goods from the database and create SelectListItem objects
                    List<SelectListItem> goods = POE.ApprGoodsDonations
                        .Select(c => new SelectListItem
                        {
                            Value = c.nameOfGoods,
                            Text = c.nameOfGoods
                        })
                        .ToList();

                    // Pass the list of goods to the view using ViewBag
                    ViewBag.Goods = goods;

                    return View();
                }
                else
                {
                    var goodsDonation = POE.ApprGoodsDonations.FirstOrDefault(g => g.nameOfGoods == ag.goods);

                    if (goodsDonation != null)
                    {
                        if (goodsDonation.NumberOfItems >= ag.numberOfGoods)
                        {
                            // Create an instance of ApprAllocateGoods
                            ApprAllocateGoods m = new ApprAllocateGoods()
                            {
                                disasters = ag.disasters,
                                goods = ag.goods,
                                numberOfGoods = ag.numberOfGoods
                            };

                            // Add the new allocation to the database
                            POE.ApprAllocateGoods.Add(m);

                            // Decrement the NumberOfItems in the goods donation (Troeslen & Japikse, 2021)
                            goodsDonation.NumberOfItems -= ag.numberOfGoods;
                            POE.SaveChanges();

                            // Update the AllocatedGoods field in the TblDisaster table (Troeslen & Japikse, 2021)
                            var disaster = POE.ApprDisasters.FirstOrDefault(d => d.nameOfDisaster == ag.disasters);
                            if (disaster != null)
                            {
                                if (disaster.allocatedGoods == "None")
                                    disaster.allocatedGoods = ag.goods + ": " + ag.numberOfGoods;
                                else
                                    disaster.allocatedGoods += ", " + ag.goods + ": " + ag.numberOfGoods;

                                POE.SaveChanges();
                            }

                            // Redirect to the "ViewAllocatedGoods" action
                            return RedirectToAction("ViewAllocatedGoods");
                        }
                        else
                        {
                            // Refresh the ViewBag.ActiveDisasters
                            var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                            ViewBag.ActiveDisasters = activeDisasters;

                            ViewBag.Error = "Insufficient goods donations currently in stock.";

                            // Retrieve a list of goods from the database and create SelectListItem objects
                            List<SelectListItem> goods = POE.ApprGoodsDonations
                                .Select(c => new SelectListItem
                                {
                                    Value = c.nameOfGoods,
                                    Text = c.nameOfGoods
                                })
                                .ToList();

                            // Pass the list of goods to the view using ViewBag
                            ViewBag.Goods = goods;
                            return View();
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Goods not found";

                        // Refresh the ViewBag.ActiveDisasters
                        var activeDisasters = POE.ApprDisasters.Where(d => d.status == "Active").Select(d => d.nameOfDisaster).ToList();
                        ViewBag.ActiveDisasters = activeDisasters;

                        // Retrieve a list of goods from the database and create SelectListItem objects
                        List<SelectListItem> goods = POE.ApprGoodsDonations
                            .Select(c => new SelectListItem
                            {
                                Value = c.nameOfGoods,
                                Text = c.nameOfGoods
                            })
                            .ToList();

                        // Pass the list of goods to the view using ViewBag
                        ViewBag.Goods = goods;
                        return View();
                    }
                }
            }
            catch
            {
                ViewBag.Error = "Disaster already exists in the database";
                return View();
            }
        }

        // GET action method for displaying allocation details by ID
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult AllocatedGoodsDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the allocation with the given ID
            ApprAllocateGoods apprAllocateGoods = POE.ApprAllocateGoods.Where(e => e.allocateGoodsID == id).Single();
            return View(apprAllocateGoods);
        }

        // POST action method for deleting an allocation (from allocation details view)
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult AllocatedGoodsDetails(ApprAllocateGoods ag)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the allocation and save changes
            POE.Remove(ag);
            POE.SaveChanges();

            // Redirect to the "ViewAllocatedGoods" action in the "AllocatedGoods" controller
            return RedirectToAction("ViewAllocatedGoods");
        }

        // GET action method for displaying a list of allocated goods
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult ViewAllocatedGoods()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Return the view with a list of ApprAllocateGoods from the database
            return View(POE.ApprAllocateGoods);
        }
    }
}
