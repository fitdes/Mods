
function fuelListeners() {
    $("#fuelTypeDropDown").on("change", function () {
        var fuelType = $(this).val();
        fuelTypeTableBuild(fuelType);
    });

    $(function () {
        $("#fuelDateInput").datepicker({
            dateFormat: "dd/mm/yy"
        });
    });

}

function autoFillHtml() {
    //ajaxPopulateTankDropDown();
    //var dDown = document.getElementById('tankDropDown');
    //dDown.innerHTML = '';

    
}

function fillFuelTankDropDown(html) {

}