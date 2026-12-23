(function ($) {
  'use strict';

  // Delegation: one listener on the table hears every score, also the rows that a
  // postback or an AJAX call adds later.
  $('#StudentGrid').on('input', '.score', function () {
    markInvalid($(this));
    showAverage();
  });

  function markInvalid($score) {
    $score.toggleClass('invalid', !isScore($score.val()));
  }

  function isScore(text) {
    return /^\d{1,2}(\.\d)?$/.test(text) && Number(text) <= 20;
  }

  function showAverage() {
    var scores = $('.score')
      .map(function () {
        return isScore(this.value) ? Number(this.value) : null;
      })
      .get();
    var sum = scores.reduce(function (total, score) {
      return total + score;
    }, 0);
    $('#average').text(scores.length ? (sum / scores.length).toFixed(1) : '-');
  }

  // Closure: `latest` belongs to this function only, and each answer remembers its own
  // number. A slow answer that arrives late cannot replace a newer one.
  var search = (function () {
    var latest = 0;
    return function (course, text) {
      var current = ++latest;
      return $.getJSON('Search.ashx', { course: course, text: text }).then(function (found) {
        return current === latest ? found : null;
      });
    };
  })();

  window.gradebook = { search: search };
  showAverage();
})(jQuery);
