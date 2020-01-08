// Constants
const projectDropDown = "project_project_dropDown";
var firstLoad = false;

function projectsListeners() {
    
    // Elements
    var projDd = document.getElementById(projectDropDown);
    
    // Accordion menus
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }

    // Testing add row
    var testing = $(".testing");
    $(testing).on("click", function () { AddColumn() });

    // Filter engine table
    $(projDd).on("change", function () {        
        if (projDd.selectedIndex === 0) {
            ResetTableFilter();
        }
        else {            
            var selection = projDd.options[projDd.selectedIndex].text;
            FilterTable(selection, 3);
        }
        if (!firstLoad) {
            accordionMenu(0);
            firstLoad = true;
        }
        accordionMenuResize(0);
    });

    // Engine info
    GetTableData("eng");
}