function onLoad() {
    // Load fuel table
    var tableJson = {
        sqlTable: "fuel",
        tableElement: "fuelViewTable"
    }
    GetTableDataJson(tableJson);
}