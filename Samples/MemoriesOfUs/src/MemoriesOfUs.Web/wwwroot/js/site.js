// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.



// February 15, 2027 at midnight
// Uses the visitor's local timezone

const targetDate = new Date(2027, 1, 15, 0, 0, 0).getTime();
function calculateDaysLeft() {
    const now = new Date().getTime();
    const timeDifference = targetDate - now;
    const daysLeft = Math.floor(timeDifference / (1000 * 60 * 60 * 24));

    // Check if element exists before trying to use it
    const countdownElement = document.getElementById("countdown");
    if (countdownElement) {
        countdownElement.innerText = daysLeft;
    }
    return daysLeft;
}

// Only calculate if countdown element exists on this page
if (document.getElementById("countdown")) {
    calculateDaysLeft();
}
