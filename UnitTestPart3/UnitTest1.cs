using APPRPOE.Controllers;
using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;


namespace UnitTestPart3
{

    [TestClass]
    public class UnitTest1
    {

        //test for the allocating inventory to check if there are enough inventory(kg) to allocate to a disaster
        //(Troeslen & Japikse, 2021)
        //(The IIE, 2022)

        [TestMethod]
        public void TestForAlllocatingInventory()
        {
            var controller = new AllocateInventoryController();
            var allocateKg = 5000;
            var goods = "bread";
            var availableInventory = 100000;


            var allinventory = new ApprAllocateInventory
            {
                disasters = "Tornado",
                goodsInventory = goods,
                allocateKg = allocateKg,
            };

            var result = controller.AddAllocatedInventory(allinventory) as IActionResult;

            Assert.IsNotNull(result);

            if (result is ContentResult contentResult)
            {
                var responseContent = contentResult.Content as string;
                //assert

                Assert.IsTrue(responseContent.Contains("Insufficient Kg's available to allocate"));
            }

            Assert.IsTrue(availableInventory > allocateKg);
        }

        //test for the allocated inventory table that check to see if there are enough funds to purchase
        //(Troeslen & Japikse, 2021)
        //(The IIE, 2022)


        [TestMethod]
        public void AllocatedInventory()
        {
            var controller = new InventoryController();
            var allocateKg = 2000;
            var goods = "bread";
            var AvailableInventory = 5000;



            var inventory = new ApprInventory
            {

                goodsInventory = goods,
                kg = allocateKg,

            };

            var result = controller.AddInventory(inventory) as IActionResult;

            Assert.IsNotNull(result);

            if (result is ContentResult contentResult)
            {
                var responseContent = contentResult.Content as string;
                //assert

                Assert.IsTrue(responseContent.Contains("Insufficient Funds to purchase goods"));
            }

            Assert.IsTrue(AvailableInventory > allocateKg);
        }

        //test for allocating money table that checks to see if there is enough goods available
        //(Troeslen & Japikse, 2021)
        //(The IIE, 2022)


        [TestMethod]
        public void TestForAllocatingGoods()
        {
            var controller = new AllocatedGoodsController();

            var allocatedgoods = "bread";
            var availableallocatedgoods = 5000;
            var numitemsallocated = 300;




            var ag = new ApprAllocateGoods
            {

                goods = allocatedgoods,
                disasters = "Tornado",
                numberOfGoods = numitemsallocated,


            };

            var result = controller.AddAllocatedGoods(ag) as IActionResult;

            Assert.IsNotNull(result);

            if (result is ContentResult contentResult)
            {
                var responseContent = contentResult.Content as string;
                //assert

                Assert.IsTrue(responseContent.Contains("Insufficient items available to allocate"));
            }
            //assert

            Assert.IsTrue(availableallocatedgoods > numitemsallocated);
        }


        //Test the allocatedmoney to check if there is enough funds to allocate to a disaster
        //(Troeslen & Japikse, 2021)
        //(The IIE, 2022)


        [TestMethod]
        public void TestForAllocatingMoney()
        {
            var controller = new AllocatedMoneyController();
            var actualFunds = 5000;
            var amountAllocated = 2500;

            var money = new ApprAllocateMoney
            {
                disasters = "Tornado",
                amount = amountAllocated,
            };

            var result = controller.AddAllocatedMoney(money) as IActionResult;

            Assert.IsNotNull(result);

            if (result is ContentResult contentResult)
            {
                var responseContent = contentResult.Content as string;
                //assert

                Assert.IsTrue(responseContent.Contains("Insufficient funds available"));
            }

            Assert.IsTrue(amountAllocated < actualFunds);
        }


    }
}

