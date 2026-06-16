import { createApp } from 'vue';
import App from './App.vue';
import { router } from './router';
import './styles/global.css';
import './theme';

const app = createApp(App);
app.use(router);
app.mount('#root');
