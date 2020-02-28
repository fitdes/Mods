window.accordionMenuMemory = new Object();

function TestCellHistoryListeners() {

    // Accordion menus
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        window.accordionMenuMemory[j] = false;
        $(accordion).on("click", function () {
            setTimeout(function(){
            window.accordionMenuMemory[j] = !window.accordionMenuMemory[j];
            accordionMenu(j);
            },150)
        });
    }
    accordionMenu(0);

    $("#dateRangeSelect").on("change", function () {
        var selection = this.selectedIndex;
        setTimeout(function () { GetData(selection) }, 150);
        
    });
};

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
        table_element: table + "_viewTable",
        sql_table: table,
        days: days,
        callBack: FilterTableFunJson
    }
    GetTableDataJson(tableJson, TestCellHistoryListeners);
}