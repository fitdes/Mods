function quickOilOnload() {
    accBtns();
    makeTable();
}

function quickOilInfoListeners() {
    accBtns();
    
    $("li .formInput").keydown(function (event) {

        if (event.which == 8) {
            var b = $(this).val();
            var a = 0;
            $(this).remove();
            quickOilInfoListeners();
            accordionMenuResize(1);
        }
    });

    $("li .formInput").keyup(function (event) {
        var keyCode = event.which;
        if (keyCode == 13) {
            //event.preventDefault();
            //var a = $(this).parent();
            var ul = document.getElementById("dataInputList");
            var li = document.createElement("li");
            li.innerHTML = "<input class='formInput'/>";
            $($(this).parent()).after(li);
            //ul.appendChild(li);
            quickOilInfoListeners();
            accordionMenuResize(1);
        }
    });

    //var input = document.getElementById("firstInput");
    //input.addEventListener("keyup", function (event) {
    //    if (event.keyCode == 13) {
    //        event.preventDefault();
    //        createNewInput();
    //        sortableClickHack();
    //    }
    //})

    $('li input').on('click', function (e) {
        $(this).trigger({
            type: 'mousedown',
            which: 3
        });
    });
    $('li input').on('mousedown', function (e) {
        if (e.which == 3) {
            $(this).focus();
        }
    });

    $("input[name='sameAsBaseline']:checkbox").on("click", function () {
        if ($(this).prop("checked")) {
            var ddText = $("#baselineDD").val();
            var arr = ddText.split("/");
            var oilType = arr[0].trim();
            var fuelType = arr[1].trim();
            $("#oilTypeInput").val(oilType);
            $("#fuelTypeInput").val(fuelType);
        }
    });

    $("#baselineDD").on("change", function () {
        $("input[name='sameAsBaseline']:checkbox").prop("checked", false);
    });

    $("#dataInputList, #outlierList").sortable({
        connectWith: ".connect",
        //dropOnEmpty: true,
        helper: "clone",
        handle: ".formInput",
        cancel: ""
    });

    //$("form").sortable({
    //    handle: '.accordionButton',
    //    cancel: '',
    //    axis: 'y',
    //    containment: 'parent',
    //    tolerance: 'pointer',
    //    distance: 10,
    //    update: function (event, ui) { accBtns() }
    //});
    // Plot table of oil samples
    
    // Create search box
    
}

function createNewInput() {
    
}

function autoFillDilution() {
    var selectedRowIndex;
    $("#oilViewTable").find('tr').each(function () {
        var className = this.className;
        var isSelected = className.indexOf("selected") > -1;
        if (isSelected) {
            selectedRowIndex = this.rowIndex;
        };
    });
    var selectedRow = document.getElementById("oilViewTable").rows[selectedRowIndex];
    var eng = selectedRow.cells[8].innerHTML;
    var proj = selectedRow.cells[9].innerHTML;
    var oilHours = selectedRow.cells[7].innerHTML;
    $("#engineInput").val(eng);
    $("#projectInput").val(proj);
    $("#oilhoursInput").val(oilHours);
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
        on_click_event: autoFillDilution,
        successFun: autoOpen,
        callBack: addLinks
    }
    GetTableDataJson(params);
}

function autoOpen() {
                                                                              

    accordionMenu(0);
}

function addLinks(params){
    var tableId = params.table_element;
    iter = 0;
    var projIndex;
    var engIndex;
    var linkString1 = "<td>YES(<a class='formTableLink' href='/Services/Projects/Projects_Menu/";
    var linkString2 = "/'>See Results</a>)</td>";
    $("#" + tableId).find('tr').each(function () {
        var trow = $(this);
        if (trow.index() === 0) {
            $(trow).find('th').each(function () {
                var header = $(this);
                header.css("max-width", "none");                //Unset max width for resizable columns 
                header.append("<div></div>");                   //Add div to each 'th'
                var text = $(header).text();
                if ($(header).text() == "project Code") {
                    projIndex = header[0].cellIndex;
                } else if ($(header).text() == "engine Num") {
                    engIndex = header[0].cellIndex;
                }
            })
        } else {
            var firstCell = $(trow).find("td:first");
            var typeCell = $(trow).find("td:nth-child(3)")
            var engNum = $(trow).find('td').eq(engIndex).text();
            var proj = $(trow).find('td').eq(projIndex).text();
            if ($(firstCell).text() == "YES" && $(typeCell).text() == "Wear Metals") {
                $(firstCell).remove();
                trow.prepend(linkString1 + engNum + "/" + proj + linkString2);
            }
        }
    });
    iter += 1;

    resizableCols();
}

function resizableCols() {
    //$(function () {
    //    $('#oilViewTable tr:nth-child(1)').sortable({
    //        placeholder: 'placeholder',
    //        helper: 'clone',
    //        axis: 'x',
    //        containment: 'parent',
    //        tolerance: 'pointer',
    //        cursor: 'move',
    //        beforeStop: function (event, ui) {
    //            var d = 0;
    //        }
    //    }).disableSelection();
    //});

    $(function () {                                                             //RESIZABLE COLUMNS
        var thHeight = $("#oilViewTable th:first").height();                    //Change table name
        $("#oilViewTable th").resizable({
            handles: "e",
            minHeight: thHeight,
            maxHeight: thHeight,
            minWidth: 50,                                                       //customise max/min widths
            maxWidth: 400,
            resize: function (event, ui) {
                var sizer = $(event.target).find(">:first-child");
                $(sizer).width(ui.size.width);
            }
        });
    });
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