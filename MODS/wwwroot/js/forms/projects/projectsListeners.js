function projectsListeners() {
    accordionMenu(0);
    //##### accordion menus #####
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }
}