document.addEventListener('DOMContentLoaded', function () {
    const sidebar = document.getElementById('sidebar');
    const mainContent = document.getElementById('main-content');
    const collapseBtn = document.getElementById('sidebar-collapse-btn');
    const iconCollapse = document.getElementById('icon-collapse');
    const iconExpand = document.getElementById('icon-expand');

    let isCollapsed = false;
    let hoverTimeout = null;
    const SIDEBAR_WIDTH = 260;
    const SIDEBAR_COLLAPSED = 72;
    const HOVER_DELAY = 60;

    // Aplicar estado salvo
    const savedState = localStorage.getItem('sidebar-collapsed');
    if (savedState === 'true') {
        setCollapsed(true);
    }

    // Remover classe de inicialização (JS agora controla o estado)
    document.documentElement.classList.remove('sidebar-collapsed');

    function setCollapsed(collapsed) {
        isCollapsed = collapsed;
        if (collapsed) {
            sidebar.style.width = SIDEBAR_COLLAPSED + 'px';
            mainContent.style.marginLeft = SIDEBAR_COLLAPSED + 'px';
            sidebar.querySelectorAll('.sidebar-text').forEach(el => {
                el.style.opacity = '0';
                el.style.width = '0';
                el.style.overflow = 'hidden';
            });
            sidebar.querySelectorAll('.sidebar-item').forEach(el => {
                el.classList.add('justify-center');
                el.style.paddingLeft = '0';
                el.style.paddingRight = '0';
                el.style.gap = '0';
            });
            iconCollapse.classList.add('hidden');
            iconExpand.classList.remove('hidden');
            collapseBtn.title = 'Expandir menu';
        } else {
            sidebar.style.width = SIDEBAR_WIDTH + 'px';
            mainContent.style.marginLeft = SIDEBAR_WIDTH + 'px';
            sidebar.querySelectorAll('.sidebar-text').forEach(el => {
                el.style.opacity = '';
                el.style.width = '';
                el.style.overflow = '';
            });
            sidebar.querySelectorAll('.sidebar-item').forEach(el => {
                el.classList.remove('justify-center');
                el.style.paddingLeft = '';
                el.style.paddingRight = '';
                el.style.gap = '';
            });
            iconCollapse.classList.remove('hidden');
            iconExpand.classList.add('hidden');
            collapseBtn.title = 'Recolher menu';
        }
    }

    collapseBtn.addEventListener('click', function () {
        setCollapsed(!isCollapsed);
        localStorage.setItem('sidebar-collapsed', isCollapsed.toString());
    });

    sidebar.addEventListener('mouseenter', function () {
        if (!isCollapsed) return;
        clearTimeout(hoverTimeout);
        hoverTimeout = setTimeout(function () {
            sidebar.style.width = SIDEBAR_WIDTH + 'px';
            sidebar.querySelectorAll('.sidebar-text').forEach(el => {
                el.style.opacity = '';
                el.style.width = '';
                el.style.overflow = '';
            });
            sidebar.querySelectorAll('.sidebar-item').forEach(el => {
                el.classList.remove('justify-center');
                el.style.paddingLeft = '';
                el.style.paddingRight = '';
                el.style.gap = '';
            });
            iconCollapse.classList.remove('hidden');
            iconExpand.classList.add('hidden');
        }, HOVER_DELAY);
    });

    sidebar.addEventListener('mouseleave', function () {
        if (!isCollapsed) return;
        clearTimeout(hoverTimeout);
        hoverTimeout = setTimeout(function () {
            sidebar.style.width = SIDEBAR_COLLAPSED + 'px';
            sidebar.querySelectorAll('.sidebar-text').forEach(el => {
                el.style.opacity = '0';
                el.style.width = '0';
                el.style.overflow = 'hidden';
            });
            sidebar.querySelectorAll('.sidebar-item').forEach(el => {
                el.classList.add('justify-center');
                el.style.paddingLeft = '0';
                el.style.paddingRight = '0';
                el.style.gap = '0';
            });
            iconCollapse.classList.add('hidden');
            iconExpand.classList.remove('hidden');
        }, HOVER_DELAY);
    });
});
