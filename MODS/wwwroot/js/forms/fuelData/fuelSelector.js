
window.accordionMenuMemory = new Object();
function onLoadFuelSelector() {
    // Accordion menus
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        window.accordionMenuMemory[j] = false;
        $(accordion).on("click", function () {
            setTimeout(function () {
                AccordionAction(j);
            }, 150)
        });
    }    

    // Load fuel table
    var tableJson = {
        sqlTable: "fuel",
        tableElement: "fuelViewTable",
        successFun: AccordionAction()
    }
    GetTableDataJson(tableJson);

    //// Open View
    //setTimeout(function () {
    //    AccordionAction(1)
    //}, 400);

}

function AccordionAction(n) {
    var n = n || 0;
    window.accordionMenuMemory[n] = !window.accordionMenuMemory[n];
    accordionMenu(n);
}