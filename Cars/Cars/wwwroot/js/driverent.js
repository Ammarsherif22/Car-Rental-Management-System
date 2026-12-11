'use strict';

// Keeps the date pickers sensible: no past dates, return date after pick-up date.
(function () {
  var pickup = document.getElementById('pickupDate');
  var ret = document.getElementById('returnDate');
  if (!pickup || !ret) return;

  function ymd(date) {
    var m = String(date.getMonth() + 1).padStart(2, '0');
    var d = String(date.getDate()).padStart(2, '0');
    return date.getFullYear() + '-' + m + '-' + d;
  }

  function sync() {
    var today = new Date();
    pickup.min = ymd(today);

    var base = pickup.value ? new Date(pickup.value + 'T12:00:00') : today;
    var next = new Date(base);
    next.setDate(next.getDate() + 1);
    ret.min = ymd(next);

    if (ret.value && ret.value < ret.min) ret.value = '';
  }

  pickup.addEventListener('change', sync);
  sync();
})();