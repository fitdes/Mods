//js function to make accordion style menus smoothly extend and retract wehn user clicks them

function accordionmenu(n) {
	var accordion_buttons = document.getElementsByClassName("accordion_button");
	var accordion_panels = document.getElementsByClassName("accordion_panel");
	accordion_buttons[n].classList.toggle("accordion_button_active");
	accordion_panels[n].classList.toggle("accordion_panel_active");
	if (accordion_panels[n].style.maxHeight) {
		accordion_panels[n].style.maxHeight = null;
	} else {
		accordion_panels[n].style.maxHeight = accordion_panels[n].scrollHeight + 20 + "px";
	}
}