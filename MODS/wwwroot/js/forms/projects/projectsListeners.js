// Constants
const projectDropDown = "project_project_dropDown";
var firstLoad = false;
window.accordionMenuMemory = new Object();

function projectsListeners() {
    
    // Elements
    var projDd = document.getElementById(projectDropDown);
    
    // Accordion menus
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        window.accordionMenuMemory[j] = false;
        $(accordion).on("click", function () {
            window.accordionMenuMemory[j] = !window.accordionMenuMemory[j];
            accordionMenu(j);
        });
    }
    
    // Filter engine table
    $(projDd).on("change", function () {        
        if (projDd.selectedIndex === 0) {
            ResetTableFilter();
        }
        else {            
            var selection = projDd.options[projDd.selectedIndex].text;
            FilterTable(selection, 4, "", 3);
        }
        if (!window.accordionMenuMemory[0]) {
            window.accordionMenuMemory[0] = !window.accordionMenuMemory[0];
            accordionMenu(0);
            firstLoad = true;
        }
        if (window.accordionMenuMemory[0]) {
            accordionMenuResize(0);
        }        
    });

    // Engine info
    GetTableData("eng", "projViewTable", tableTestRecord, AddEngineColumns);
    GetTableData("trh", "testRecHistViewTable"); // tableTestRecord, AddEngineColumns);
    // Set dd to first option
    projDd.selectedIndex = 0;

    // Short delay to allow table to load
    //setTimeout(function () { AddEngineColumns(); }, 250);
    
}