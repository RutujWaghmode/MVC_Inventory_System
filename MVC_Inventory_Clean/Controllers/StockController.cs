using MVC_Inventory_Clean.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_Inventory_Clean.Controllers
{
    public class StockController : Controller
    {
        private InventoryDBEntities db = new InventoryDBEntities();

        public ActionResult Index()
        {
            var stock = db.StockTransactions.Include("Product").OrderByDescending(s => s.TransactionDate).ToList();

            return View(stock);
        }

        public ActionResult Create()
        {
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Name");
            return View();
        }


        [HttpPost]
        public ActionResult Create(StockTransaction stock)
        {
            if (ModelState.IsValid)
            {
                stock.TransactionDate = DateTime.Now;

                db.StockTransactions.Add(stock);

                var product = db.Products.Find(stock.ProductId);

                if (product == null)
                {
                    ModelState.AddModelError("", "Invalid Product selected.");
                    ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Name", stock.ProductId);
                    return View(stock);
                }

                if (stock.TransactionType == "IN")
                    product.Quantity += stock.Quantity;
                else if (stock.TransactionType == "OUT" && product.Quantity >= stock.Quantity)
                    product.Quantity -= stock.Quantity;
                else
                {
                    ModelState.AddModelError("", "Not enough stock for OUT transaction.");
                    ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Name", stock.ProductId);
                    return View(stock);
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Name", stock.ProductId);
            return View(stock);
        }

    }
}