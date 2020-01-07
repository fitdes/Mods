// Constants
var projectDropDown = "project_project_dropDown";
var engineDropDown = "project_engine_dropDown";

function projectsListeners() {
    // Initial opening
    accordionMenu(0);

    // Elements
    var projDd = document.getElementById(projectDropDown);

    // Accordion menus
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }

    // Drop-Downs
    $(projDd).on("change", function () {
        
        var selection = projDd.options[projDd.selectedIndex].text;
        conditionalDropDown('projects', 'project_engine_dropDown', selection);
    });
        
}