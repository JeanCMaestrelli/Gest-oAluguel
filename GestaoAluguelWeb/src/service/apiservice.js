import axios from "axios"

const axiosInstance = axios.create({
    // baseURL: "http://127.0.0.1:4999"
    baseURL: process.env.VUE_APP_MODE
    // baseURL: "https://localhost:44304"
})

export const api = {
    get(endpoint, params){
        return axiosInstance.get(endpoint, {params});
    },
    post(endpoint, body){
        return axiosInstance({
            method: 'post',
            url: endpoint,
            data: body
        })
        .then(function (response) {
            return response;
        })
        .catch(function (error) {
            return error;
        });    
    },
    delete(endpoint, params){
        return axiosInstance({
            method: 'delete',
            url: endpoint,
            params: params
        })
        .then(function (response) {
            return response;
        })
        .catch(function (error) {
            return error;
        }); 
    },
    patch(endpoint, body){
        return axiosInstance({
            method: 'patch',
            url: endpoint,
            data: body
        })
        .then(function (response) {
            return response;
        })
        .catch(function (error) {
            return error;
        });
    }
}