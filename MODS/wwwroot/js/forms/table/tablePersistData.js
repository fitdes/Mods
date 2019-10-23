// stores data from table in a JSON object
// this can be queried, sorted etc. without another call to the database
function storeData(dataFeed) {
    var obj = JSON.parse(dataFeed);
    var table = obj + 1;
}