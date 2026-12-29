import { createApp } from 'vue'
import ClientHttp from './services/client_http'



import App from './App.vue'


const clientHttp = new ClientHttp();
const app = createApp(App);

app.config.globalProperties.$http = clientHttp;


app.mount('#app')
