<template>
    <div id="login">
        <h1>Login</h1>
        <input type="text" name="username" v-model="input.username" placeholder="Username" />
        <input type="password" name="password" v-model="input.password" placeholder="Password" />
        <button type="button" v-on:click="login()">Login</button>
    </div>
</template>
<script>
import { api } from "../service/apiservice.js"

export default {
    name: 'Login',
    data() {
        return {
            input: {
                username: "",
                password: ""
            }
        }
    },
    methods: {
        login() {
            if(this.input.username != "" && this.input.password != "") {
                let data = {
                    "user": this.input.username,
                    "password": this.input.password
                }
                api.get("/Usuario/LoginUser", data).then(r=>{
                    if(r.status != 200){
                        return this.$toast.error('Login/senha incorretos. Erro:' + r.status);
                    }
                    this.$emit("autenticado", true);
                    localStorage.logado = true;
                    this.$store.commit("changeUser", r.data.data[0])
                });
            } else {
                this.$toast.error('Login/senha são campos obrigatórios.');
                localStorage.logado = false;
            }
        }
    },
    mounted() {
        localStorage.logado = JSON.parse('false');
    }
}
</script>

<style scoped>
    #login {
        width: 500px;
        border: 1px solid #CCCCCC;
        background-color: #FFFFFF;
        margin: auto;
        margin-top: 200px;
        padding: 20px;
    }
</style>