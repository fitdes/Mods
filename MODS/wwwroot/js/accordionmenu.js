//js function to make accordion style menus smoothly extend and retract wehn user clicks them

function accordionMenu(n) {
	var accordion_buttons = document.getElementsByClassName("accordion_button");
    var accordion_panels = document.getElementsByClassName("accordion_panel");
    if (accordion_buttons.length > 0) {
        accordion_buttons[n].classList.toggle("accordion_button_active");	//for button colour
        accordion_panels[n].classList.toggle("accordion_panel_active");		//for panel outline
        if (accordion_panels[n].style.maxHeight) {	//if max height != 0
            accordion_panels[n].style.maxHeight = null;
        } else {
            accordion_panels[n].style.maxHeight = accordion_panels[n].scrollHeight + 20 + "px";
        };
    };
}