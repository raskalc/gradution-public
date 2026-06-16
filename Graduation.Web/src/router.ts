import { createRouter, createWebHistory } from 'vue-router';
import { auth, fetchUser, isClient } from './auth';

import LoginPage from './pages/LoginPage.vue';
import DashboardPage from './pages/DashboardPage.vue';
import ClientsPage from './pages/ClientsPage.vue';
import SitesPage from './pages/SitesPage.vue';
import NomenclaturePage from './pages/NomenclaturePage.vue';
import MaintenanceKindsPage from './pages/MaintenanceKindsPage.vue';
import MaintenancePage from './pages/MaintenancePage.vue';
import RepairsPage from './pages/RepairsPage.vue';
import JournalPage from './pages/JournalPage.vue';
import PartReplacementsPage from './pages/PartReplacementsPage.vue';
import SalesPage from './pages/SalesPage.vue';
import ReportsPage from './pages/ReportsPage.vue';
import AlertsPage from './pages/AlertsPage.vue';
import UsersPage from './pages/UsersPage.vue';
import CabinetDashboard from './pages/CabinetDashboard.vue';
import CabinetEquipmentPage from './pages/CabinetEquipmentPage.vue';
import CabinetRequestsPage from './pages/CabinetRequestsPage.vue';

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/login', component: LoginPage, meta: { guest: true } },
    { path: '/', component: DashboardPage },
    { path: '/clients', component: ClientsPage },
    { path: '/sites', component: SitesPage },
    { path: '/nomenclature', component: NomenclaturePage },
    { path: '/maintenance-kinds', component: MaintenanceKindsPage },
    { path: '/maintenance', component: MaintenancePage },
    { path: '/repairs', component: RepairsPage },
    { path: '/journal', component: JournalPage },
    { path: '/part-replacements', component: PartReplacementsPage },
    { path: '/sales', component: SalesPage },
    { path: '/reports', component: ReportsPage },
    { path: '/alerts', component: AlertsPage },
    { path: '/users', component: UsersPage },
    { path: '/cabinet', component: CabinetDashboard, meta: { client: true } },
    { path: '/cabinet/equipment', component: CabinetEquipmentPage, meta: { client: true } },
    { path: '/cabinet/requests', component: CabinetRequestsPage, meta: { client: true } },
  ],
});

router.beforeEach(async (to) => {
  if (!auth.loaded) {
    await fetchUser();
  }

  if (!to.meta.guest && !auth.user) {
    return '/login';
  }

  if (to.meta.guest && auth.user) {
    return isClient() ? '/cabinet' : '/';
  }

  if (auth.user && isClient() && !to.path.startsWith('/cabinet')) {
    return '/cabinet';
  }
});
