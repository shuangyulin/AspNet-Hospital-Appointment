const base = {
    get() {
        return {
            url : "http://localhost:8080/netdpfb2d07/",
            name: "netdpfb2d07",
            // 退出到首页链接
            indexUrl: 'http://localhost:8080/netdpfb2d07/front/dist/index.html'
        };
    },
    getProjectName(){
        return {
            projectName: "医院预约系统"
        } 
    }
}
export default base
