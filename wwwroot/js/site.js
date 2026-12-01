// Aurora CMS — small UI helpers (no framework needed)

document.addEventListener('DOMContentLoaded', function () {
  // Fade-in on scroll for post cards
  var revealEls = document.querySelectorAll('.reveal');
  if (revealEls.length && 'IntersectionObserver' in window) {
    document.documentElement.classList.add('reveal-ready');
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (en, i) {
        if (en.isIntersecting) {
          var el = en.target;
          setTimeout(function () { el.classList.add('in'); }, (i % 4) * 70);
          io.unobserve(el);
        }
      });
    }, { threshold: 0.08 });
    revealEls.forEach(function (el) { io.observe(el); });
  }

  // Admin sidebar toggle on small screens
  var toggle = document.getElementById('sidebarToggle');
  var sidebar = document.getElementById('adminSidebar');
  if (toggle && sidebar) {
    toggle.addEventListener('click', function () {
      sidebar.classList.toggle('open');
    });
  }

  // Auto-dismiss alerts after a few seconds
  document.querySelectorAll('[data-autodismiss]').forEach(function (el) {
    setTimeout(function () {
      el.style.transition = 'opacity .4s ease';
      el.style.opacity = '0';
      setTimeout(function () { el.remove(); }, 400);
    }, 3800);
  });

  // Simple **bold** / *italic* wrapping for the content textarea
  document.querySelectorAll('[data-format]').forEach(function (btn) {
    btn.addEventListener('click', function () {
      var targetId = btn.getAttribute('data-target');
      var textarea = document.getElementById(targetId);
      if (!textarea) return;
      var wrap = btn.getAttribute('data-format');
      var start = textarea.selectionStart;
      var end = textarea.selectionEnd;
      var selected = textarea.value.substring(start, end) || 'text';
      var token = wrap === 'bold' ? '**' : '*';
      var newValue = textarea.value.substring(0, start) + token + selected + token + textarea.value.substring(end);
      textarea.value = newValue;
      textarea.focus();
    });
  });

  // "Share" button — copies the current page URL to the clipboard
  document.querySelectorAll('[data-copy-link]').forEach(function (btn) {
    btn.addEventListener('click', function () {
      var url = window.location.href;
      var showToast = function () {
        var toast = document.getElementById('copyToast');
        if (!toast) {
          toast = document.createElement('div');
          toast.id = 'copyToast';
          toast.className = 'copy-toast';
          document.body.appendChild(toast);
        }
        toast.textContent = 'Link copied to clipboard!';
        requestAnimationFrame(function () { toast.classList.add('show'); });
        setTimeout(function () { toast.classList.remove('show'); }, 2200);
      };

      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(url).then(showToast).catch(function () {
          window.prompt('Copy this link:', url);
        });
      } else {
        window.prompt('Copy this link:', url);
      }
    });
  });
});
