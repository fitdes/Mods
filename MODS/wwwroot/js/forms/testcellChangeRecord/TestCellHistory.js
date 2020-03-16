window.accordionMenuMemory = new Object();

function TestCellHistoryListeners() {

    // Accordion menus
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        window.accordionMenuMemory[j] = false;
        $(accordion).on("click", function () {
            setTimeout(function(){
                AccordionAction(j);
            },150)
        });
    }
    // Open View
    setTimeout(function () {
        AccordionAction(1)
    }, 250);


    GetData();
    DateRange();
};

function DateRange() {
    $("#dateRangeSelect").on("change", function () {
        var selection = this.selectedIndex;
        setTimeout(function () { GetData(selection) }, 150);
    });
}

function AccordionAction(n) {
    window.accordionMenuMemory[n] = !window.accordionMenuMemory[n];
    accordionMenu(n);
}

function GetData(selection) {
    var days;
    switch (selection) {
        case 1:
            days = 94;
            break;
        case 2:
            days = 183;
        case 3:
            days = 366;
        case 4:
            days = 0;
            break;
        default:
            days = 28;
            break;
    }
    var table = "test_cell_history";
    var tableJson = {
        tableElement: table + "_viewTable",
        sqlTable: table,
        days: days
//        callBack: FilterTableFunJson
    }
    GetTableDataJson(tableJson, DateRange);
}