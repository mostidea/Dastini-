try {
  // Açýlýr menülerin dýþýna týklanmasýný engelle
  document.querySelectorAll(".dropdown-menu.stop").forEach(menu => {
    menu.addEventListener("click", e => e.stopPropagation());
  });
} catch (e) { console.error("Dropdown menu error:", e); }

try {
  lucide.createIcons();
} catch (e) { console.error("Lucide icon error:", e); }

try {
  var themeColorToggle = document.getElementById("light-dark-mode");

  // LocalStorage'dan tema yükle
  var savedTheme = localStorage.getItem("theme") || "light";
  document.documentElement.setAttribute("data-bs-theme", savedTheme);

  // Tema deðiþtirme iþlevi
  themeColorToggle?.addEventListener("click", function () {
    var currentTheme = document.documentElement.getAttribute("data-bs-theme");
    var newTheme = currentTheme === "light" ? "dark" : "light";

    // Temayý deðiþtir ve localStorage'a kaydet
    document.documentElement.setAttribute("data-bs-theme", newTheme);
    localStorage.setItem("theme", newTheme);
  });
} catch (e) { console.error("Theme toggle error:", e); }

try {
  var collapsedToggle = document.querySelector(".mobile-menu-btn");
  var overlay = document.querySelector(".startbar-overlay");

  const changeSidebarSize = () => {
    let width = window.innerWidth;
    document.body.setAttribute("data-sidebar-size", (width >= 310 && width <= 1440) ? "collapsed" : "default");
  };

  collapsedToggle?.addEventListener("click", () => {
    document.body.setAttribute("data-sidebar-size",
      document.body.getAttribute("data-sidebar-size") === "collapsed" ? "default" : "collapsed");
  });

  overlay?.addEventListener("click", () => {
    document.body.setAttribute("data-sidebar-size", "collapsed");
  });

  window.addEventListener("resize", changeSidebarSize);
  changeSidebarSize();
} catch (e) { console.error("Sidebar error:", e); }

try {
  // Tooltip ve popoverleri etkinleþtir
  document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => new bootstrap.Tooltip(el));
  document.querySelectorAll('[data-bs-toggle="popover"]').forEach(el => new bootstrap.Popover(el));
} catch (e) { console.error("Bootstrap tooltip/popover error:", e); }

function windowScroll() {
  var topbar = document.getElementById("topbar-custom");
  if (topbar) {
    if (document.body.scrollTop > 50 || document.documentElement.scrollTop > 50) {
      topbar.classList.add("nav-sticky");
    } else {
      topbar.classList.remove("nav-sticky");
    }
  }
}
window.addEventListener("scroll", windowScroll);

const initVerticalMenu = () => {
  document.querySelectorAll(".navbar-nav li [data-bs-toggle='collapse']").forEach(item => {
    item.addEventListener("click", e => e.preventDefault());
  });

  document.querySelectorAll(".navbar-nav li .collapse").forEach(collapse => {
    collapse.addEventListener("show.bs.collapse", e => {
      document.querySelectorAll(".navbar-nav .collapse.show").forEach(openCollapse => {
        if (openCollapse !== e.target) new bootstrap.Collapse(openCollapse).hide();
      });
    });
  });

  // Aktif menüleri belirleme
  document.querySelectorAll(".navbar-nav a").forEach(link => {
    if (link.href === window.location.href.split(/[?#]/)[0]) {
      link.classList.add("active");
      let parent = link.closest(".collapse");
      while (parent) {
        parent.classList.add("show");
        parent.parentElement.children[0].classList.add("active");
        parent.parentElement.children[0].setAttribute("aria-expanded", "true");
        parent = parent.parentElement.closest(".collapse");
      }
    }
  });

  // Aktif menüyü yukarý kaydýrma
  setTimeout(() => {
    var activeLink = document.querySelector(".nav-item li a.active");
    if (activeLink) {
      var mainNav = document.querySelector(".main-nav .simplebar-content-wrapper");
      if (mainNav) {
        var offsetTop = activeLink.offsetTop - 300;
        if (offsetTop > 100) {
          let scrollStep = 600, startTime = 0, currentPosition = mainNav.scrollTop, distance = offsetTop - currentPosition;
          function smoothScroll() {
            startTime += 20;
            let progress = startTime / (scrollStep / 2);
            let position = progress < 1 ? (distance / 2 * progress * progress) + currentPosition
              : (-distance / 2 * ((--progress) * (progress - 2) - 1)) + currentPosition;
            mainNav.scrollTop = position;
            if (startTime < scrollStep) setTimeout(smoothScroll, 20);
          }
          smoothScroll();
        }
      }
    }
  }, 200);
};
initVerticalMenu();
