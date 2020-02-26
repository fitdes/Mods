function quickOilInfoListeners() {
    accBtns();

    $("form").sortable({
        handle: '.accordionButton',
        cancel: '',
        axis: 'y',
        containment: 'parent',
        tolerance: 'pointer',
        distance: 10,
        update: function (event, ui) { accBtns() }
    });
    // Plot table of oil samples
    makeTable();
    // Create search box
    
}

function accBtns() {
    for (var i = 0; i <= 2; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).unbind();
        $(accordion).on("click", function () { accordionMenu(j) });
    }
}

function makeTable() {
    var params = {
        sql_table: "obi", // Oil Bottle Info
        table_element: "oilViewTable",
        successFun: autoOpen
    }
    GetTableDataJson(params);
}

function autoOpen() {
    accordionMenu(0);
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