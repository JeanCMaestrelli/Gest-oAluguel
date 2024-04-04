import Vue from 'vue'
import App from './App.vue'
import { BootstrapVue, IconsPlugin } from 'bootstrap-vue'
import Popper from 'vue-popperjs';
import router from "./router.js"
import Toast from "vue-toastification";
import store from "./store.js"
import money from 'v-money'

Vue.config.productionTip = false

// Import Bootstrap an BootstrapVue CSS files (order is important)
import 'bootstrap/dist/css/bootstrap.css'
import 'bootstrap-vue/dist/bootstrap-vue.css'
import 'vue-popperjs/dist/vue-popper.css';
import "vue-toastification/dist/index.css";
import VueTheMask from 'vue-the-mask'

Vue.use(BootstrapVue)
Vue.use(IconsPlugin)
Vue.use(Popper)
Vue.use(VueTheMask)
Vue.use(money, {
  decimal: ',',
  thousands: '.',
  prefix: 'R$ ',
  precision: 2
})

const options = {
  timeout: 2000
};
Vue.use(Toast, options);

Vue.filter('formatDate', value => {
  let toDate = new Date(value);
  return toDate.toLocaleDateString('pt-BR');
},
'formatCurrency', value =>{
  console.log(value);
});

new Vue({
  router,
  store,
  render: h => h(App),
}).$mount('#app')