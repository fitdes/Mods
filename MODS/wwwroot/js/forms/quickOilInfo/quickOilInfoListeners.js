function quickOilInfoListeners(){
    // Plot table of oil samples
    makeTable();
    // Create search box
    
}

function makeTable() {
    var params = {
        sql_table: "obi", // Oil Bottle Info
        table_element: "oilViewTable",
        //successFun: changetoIcon
    }
    GetTableDataJson(params);
}

//function changetoIcon() {
//    var rows = $("#oilViewTable tr")
//    for (var i = 1; i < rows.length; i++) {
//        var row = document.getElementById("oilViewTable").rows[i];
//        //var cell = row.cells[0].html();
//        var cellText = $(row).find("td:first").text();
//        if (cellText == "YES") {
//            var cell = row.cells[0];
//            cell.innerHTML = "<img src='wwwroot\images\logos-icons_png\add.png'"
//        }
//    }
//}