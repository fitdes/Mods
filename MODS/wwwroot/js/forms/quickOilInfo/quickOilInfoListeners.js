function quickOilInfoListeners(){
    // Plot table of oil samples
    makeTable();
    // Create search box
    
}

function makeTable() {
    var params = {
        sql_table: "obi", // Oil Bottle Info
        table_element: "oilViewTable",
    }
    GetTableDataJson(params);
}