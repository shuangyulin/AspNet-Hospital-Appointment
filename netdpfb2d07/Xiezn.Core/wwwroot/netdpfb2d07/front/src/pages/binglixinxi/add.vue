<template>
	<div class="add-update-preview">
		<el-form
			class="add-update-form"
			ref="ruleForm"
			:model="ruleForm"
			:rules="rules"
			label-width="120px"
			>
			<el-form-item class="add-item" label="病历编号" prop="binglibianhao">
				<el-input v-model="ruleForm.binglibianhao" placeholder="病历编号" disabled></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="科室名称" prop="keshimingcheng">
				<el-input v-model="ruleForm.keshimingcheng" 
					placeholder="科室名称" clearable :disabled=" false  ||ro.keshimingcheng"></el-input>
			</el-form-item>
			<el-form-item class="add-item"  label="科室分类" prop="keshifenlei">
				<el-select v-model="ruleForm.keshifenlei" placeholder="请选择科室分类" :disabled=" false  ||ro.keshifenlei" >
					<el-option
						v-for="(item,index) in keshifenleiOptions"
						:key="index"
						:label="item"
						:value="item">
					</el-option>
				</el-select>
			</el-form-item>
			<el-form-item class="add-item" label="图片" v-if="type!='cross' || (type=='cross' && !ro.tupian)" prop="tupian">
				<file-upload
					tip="点击上传图片"
					action="file/upload"
					:limit="3"
					:multiple="true"
					:fileUrls="ruleForm.tupian?ruleForm.tupian:''"
					@change="tupianUploadChange"
					></file-upload>
			</el-form-item>
			<el-form-item class="add-item" v-else label="图片" prop="tupian">
				<img v-if="ruleForm.tupian.substring(0,4)=='http'" class="upload-img" v-bind:key="index" :src="ruleForm.tupian.split(',')[0]">
				<img v-else class="upload-img" v-bind:key="index" v-for="(item,index) in ruleForm.tupian.split(',')" :src="baseUrl+item">
			</el-form-item>
			<el-form-item class="add-item" label="病历报告" prop="binglibaogao">
				<file-upload
					tip="点击上传病历报告"
					action="file/upload"
					:limit="1"
					:type="3"
					:multiple="true"
					:fileUrls="ruleForm.binglibaogao?ruleForm.binglibaogao:''"
					@change="binglibaogaoUploadChange"
					></file-upload>
			</el-form-item>  
			<el-form-item class="add-item" label="检查报告" prop="jianchabaogao">
				<file-upload
					tip="点击上传检查报告"
					action="file/upload"
					:limit="1"
					:type="3"
					:multiple="true"
					:fileUrls="ruleForm.jianchabaogao?ruleForm.jianchabaogao:''"
					@change="jianchabaogaoUploadChange"
					></file-upload>
			</el-form-item>  
			<el-form-item class="add-item" label="化验报告" prop="huayanbaogao">
				<file-upload
					tip="点击上传化验报告"
					action="file/upload"
					:limit="1"
					:type="3"
					:multiple="true"
					:fileUrls="ruleForm.huayanbaogao?ruleForm.huayanbaogao:''"
					@change="huayanbaogaoUploadChange"
					></file-upload>
			</el-form-item>  
			<el-form-item class="add-item" label="治疗方案" prop="zhiliaofangan">
				<file-upload
					tip="点击上传治疗方案"
					action="file/upload"
					:limit="1"
					:type="3"
					:multiple="true"
					:fileUrls="ruleForm.zhiliaofangan?ruleForm.zhiliaofangan:''"
					@change="zhiliaofanganUploadChange"
					></file-upload>
			</el-form-item>  
			<el-form-item class="add-item" label="记录时间" prop="jilushijian">
				<el-date-picker
					:disabled=" false  ||ro.jilushijian"
					value-format="yyyy-MM-dd HH:mm:ss"
					v-model="ruleForm.jilushijian" 
					type="datetime"
					placeholder="记录时间">
				</el-date-picker>
			</el-form-item>
			<el-form-item class="add-item" label="医生账号" prop="yishengzhanghao">
				<el-input v-model="ruleForm.yishengzhanghao" 
					placeholder="医生账号" clearable :disabled=" false  ||ro.yishengzhanghao"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="医生姓名" prop="yishengxingming">
				<el-input v-model="ruleForm.yishengxingming" 
					placeholder="医生姓名" clearable :disabled=" false  ||ro.yishengxingming"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="患者账号" prop="huanzhezhanghao">
				<el-input v-model="ruleForm.huanzhezhanghao" 
					placeholder="患者账号" clearable :disabled=" false  ||ro.huanzhezhanghao"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="患者姓名" prop="huanzhexingming">
				<el-input v-model="ruleForm.huanzhexingming" 
					placeholder="患者姓名" clearable :disabled=" false  ||ro.huanzhexingming"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="患者电话" prop="huanzhedianhua">
				<el-input v-model="ruleForm.huanzhedianhua" 
					placeholder="患者电话" clearable :disabled=" false  ||ro.huanzhedianhua"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="年龄" prop="nianling">
				<el-input v-model="ruleForm.nianling" 
					placeholder="年龄" clearable :disabled=" false  ||ro.nianling"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="就诊卡号" prop="jiuzhenkahao">
				<el-input v-model="ruleForm.jiuzhenkahao" 
					placeholder="就诊卡号" clearable :disabled=" false  ||ro.jiuzhenkahao"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="医嘱" prop="yizhu">
				<el-input
					type="textarea"
					:rows="8"
					placeholder="医嘱"
					v-model="ruleForm.yizhu">
					</el-input>
			</el-form-item>

			<el-form-item class="add-btn-item">
				<el-button class="submitBtn"  type="primary" @click="onSubmit">
					<span class="icon iconfont icon-kaitongfuwu"></span>
					<span class="text">提交</span>
				</el-button>
				<el-button class="closeBtn" @click="back()">
					<span class="icon iconfont icon-shanchu1"></span>
					<span class="text">取消</span>
				</el-button>
			</el-form-item>
		</el-form>
	</div>
</template>

<script>
	export default {
		data() {
			return {
				id: '',
				baseUrl: '',
				ro:{
					binglibianhao : false,
					keshimingcheng : false,
					keshifenlei : false,
					tupian : false,
					binglibaogao : false,
					jianchabaogao : false,
					huayanbaogao : false,
					yizhu : false,
					zhiliaofangan : false,
					jilushijian : false,
					yishengzhanghao : false,
					yishengxingming : false,
					huanzhezhanghao : false,
					huanzhexingming : false,
					huanzhedianhua : false,
					nianling : false,
					jiuzhenkahao : false,
					crossuserid : false,
					crossrefid : false,
				},
				type: '',
				userTableName: localStorage.getItem('UserTableName'),
				ruleForm: {
					binglibianhao: this.getUUID(),
					keshimingcheng: '',
					keshifenlei: '',
					tupian: '',
					binglibaogao: '',
					jianchabaogao: '',
					huayanbaogao: '',
					yizhu: '',
					zhiliaofangan: '',
					jilushijian: '',
					yishengzhanghao: '',
					yishengxingming: '',
					huanzhezhanghao: '',
					huanzhexingming: '',
					huanzhedianhua: '',
					nianling: '',
					jiuzhenkahao: '',
					crossuserid: '',
					crossrefid: '',
				},
				keshifenleiOptions: [],


				rules: {
					binglibianhao: [
					],
					keshimingcheng: [
						{ required: true, message: '科室名称不能为空', trigger: 'blur' },
					],
					keshifenlei: [
					],
					tupian: [
					],
					binglibaogao: [
						{ required: true, message: '病历报告不能为空', trigger: 'blur' },
					],
					jianchabaogao: [
					],
					huayanbaogao: [
					],
					yizhu: [
					],
					zhiliaofangan: [
						{ required: true, message: '治疗方案不能为空', trigger: 'blur' },
					],
					jilushijian: [
						{ required: true, message: '记录时间不能为空', trigger: 'blur' },
					],
					yishengzhanghao: [
					],
					yishengxingming: [
						{ required: true, message: '医生姓名不能为空', trigger: 'blur' },
					],
					huanzhezhanghao: [
					],
					huanzhexingming: [
					],
					huanzhedianhua: [
					],
					nianling: [
					],
					jiuzhenkahao: [
					],
					crossuserid: [
					],
					crossrefid: [
					],
				},
				centerType: false,
			};
		},
		computed: {



		},
		components: {
		},
		created() {
			if(this.$route.query.centerType){
				this.centerType = true
			}
			//this.bg();
			let type = this.$route.query.type ? this.$route.query.type : '';
			this.init(type);
			this.baseUrl = this.$config.baseUrl;
			this.ruleForm.jilushijian = this.getCurDateTime()
		},
		methods: {
			getMakeZero(s) {
				return s < 10 ? '0' + s : s;
			},
			// 下载
			download(file){
				window.open(`${file}`)
			},
			// 初始化
			init(type) {
				this.type = type;
				if(type=='cross'){
					var obj = JSON.parse(localStorage.getItem('crossObj'));
					for (var o in obj){
						if(o=='binglibianhao'){
							this.ruleForm.binglibianhao = obj[o];
							this.ro.binglibianhao = true;
							continue;
						}
						if(o=='keshimingcheng'){
							this.ruleForm.keshimingcheng = obj[o];
							this.ro.keshimingcheng = true;
							continue;
						}
						if(o=='keshifenlei'){
							this.ruleForm.keshifenlei = obj[o];
							this.ro.keshifenlei = true;
							continue;
						}
						if(o=='tupian'){
							this.ruleForm.tupian = obj[o].split(",")[0];
							this.ro.tupian = true;
							continue;
						}
						if(o=='binglibaogao'){
							this.ruleForm.binglibaogao = obj[o];
							this.ro.binglibaogao = true;
							continue;
						}
						if(o=='jianchabaogao'){
							this.ruleForm.jianchabaogao = obj[o];
							this.ro.jianchabaogao = true;
							continue;
						}
						if(o=='huayanbaogao'){
							this.ruleForm.huayanbaogao = obj[o];
							this.ro.huayanbaogao = true;
							continue;
						}
						if(o=='yizhu'){
							this.ruleForm.yizhu = obj[o];
							this.ro.yizhu = true;
							continue;
						}
						if(o=='zhiliaofangan'){
							this.ruleForm.zhiliaofangan = obj[o];
							this.ro.zhiliaofangan = true;
							continue;
						}
						if(o=='jilushijian'){
							this.ruleForm.jilushijian = obj[o];
							this.ro.jilushijian = true;
							continue;
						}
						if(o=='yishengzhanghao'){
							this.ruleForm.yishengzhanghao = obj[o];
							this.ro.yishengzhanghao = true;
							continue;
						}
						if(o=='yishengxingming'){
							this.ruleForm.yishengxingming = obj[o];
							this.ro.yishengxingming = true;
							continue;
						}
						if(o=='huanzhezhanghao'){
							this.ruleForm.huanzhezhanghao = obj[o];
							this.ro.huanzhezhanghao = true;
							continue;
						}
						if(o=='huanzhexingming'){
							this.ruleForm.huanzhexingming = obj[o];
							this.ro.huanzhexingming = true;
							continue;
						}
						if(o=='huanzhedianhua'){
							this.ruleForm.huanzhedianhua = obj[o];
							this.ro.huanzhedianhua = true;
							continue;
						}
						if(o=='nianling'){
							this.ruleForm.nianling = obj[o];
							this.ro.nianling = true;
							continue;
						}
						if(o=='jiuzhenkahao'){
							this.ruleForm.jiuzhenkahao = obj[o];
							this.ro.jiuzhenkahao = true;
							continue;
						}
						if(o=='crossuserid'){
							this.ruleForm.crossuserid = obj[o];
							this.ro.crossuserid = true;
							continue;
						}
						if(o=='crossrefid'){
							this.ruleForm.crossrefid = obj[o];
							this.ro.crossrefid = true;
							continue;
						}
					}
				}else if(type=='edit'){
					this.info()
				}
				// 获取用户信息
				this.$http.get(this.userTableName + '/session', {emulateJSON: true}).then(res => {
					if (res.data.code == 0) {
						var json = res.data.data;
						if((json.huanzhezhanghao!=''&&json.huanzhezhanghao) || json.huanzhezhanghao==0){
							this.ruleForm.huanzhezhanghao = json.huanzhezhanghao;
							this.ro.huanzhezhanghao = true;
						}
						if((json.huanzhexingming!=''&&json.huanzhexingming) || json.huanzhexingming==0){
							this.ruleForm.huanzhexingming = json.huanzhexingming;
							this.ro.huanzhexingming = true;
						}
						if((json.huanzhedianhua!=''&&json.huanzhedianhua) || json.huanzhedianhua==0){
							this.ruleForm.huanzhedianhua = json.huanzhedianhua;
							this.ro.huanzhedianhua = true;
						}
						if((json.nianling!=''&&json.nianling) || json.nianling==0){
							this.ruleForm.nianling = json.nianling;
							this.ro.nianling = true;
						}
					}
				});
				this.$http.get('option/keshifenlei/keshifenlei', {emulateJSON: true}).then(res => {
					if (res.data.code == 0) {
						this.keshifenleiOptions = res.data.data;
					}
				});

				if (localStorage.getItem('raffleType') && localStorage.getItem('raffleType') != null) {
					localStorage.removeItem('raffleType')
					setTimeout(() => {
						this.onSubmit()
					}, 300)
				}
			},

			// 多级联动参数
			// 多级联动参数
			info() {
				this.$http.get(`binglixinxi/detail/${this.$route.query.id}`, {emulateJSON: true}).then(res => {
					if (res.data.code == 0) {
						this.ruleForm = res.data.data;
					}
				});
			},
			// 提交
			async onSubmit() {
				if(this.ruleForm.binglibianhao){
					this.ruleForm.binglibianhao = String(this.ruleForm.binglibianhao)
				}
				//更新跨表属性
				var crossuserid;
				var crossrefid;
				var crossoptnum;
				var finishNum = 0;
				await this.$refs["ruleForm"].validate(async valid => {
					if(valid) {
						if(this.type=='cross'){
							var statusColumnName = localStorage.getItem('statusColumnName');
							var statusColumnValue = localStorage.getItem('statusColumnValue');
							if(statusColumnName && statusColumnName!='') {
								var obj = JSON.parse(localStorage.getItem('crossObj'));
								if(!statusColumnName.startsWith("[")) {
									for (var o in obj){
										if(o==statusColumnName){
											obj[o] = statusColumnValue;
										}
									}
									var table = localStorage.getItem('crossTable');
									await this.$http.post(table+'/update', obj).then(res => {});
								}
								else {
									crossuserid=Number(localStorage.getItem('frontUserid'));
									crossrefid=obj['id'];
									crossoptnum=localStorage.getItem('statusColumnName');
									crossoptnum=crossoptnum.replace(/\[/,"").replace(/\]/,"");
								}
							}
							if(crossrefid && crossuserid) {
								this.ruleForm.crossuserid=crossuserid;
								this.ruleForm.crossrefid=crossrefid;
								var params = {
									page: 1,
									limit: 10,
									crossuserid:crossuserid,
									crossrefid:crossrefid,
								}
								await this.$http.get('binglixinxi/list', {
									params: params
								}).then(res => {
									finishNum = res.data.data.total
								});
							}
							if(finishNum>=crossoptnum) {
								this.$message({
									message: localStorage.getItem('tips'),
									type: 'error',
									duration: 1500,
								});
								return false;
							}
						}


						await this.$http.post(`binglixinxi/${this.ruleForm.id?'update':this.centerType?'save':'add'}`, this.ruleForm).then(async res => {
							if (res.data.code == 0) {
								this.$message({
									message: '操作成功',
									type: 'success',
									duration: 1500,
									onClose: () => {
										this.$router.go(-1);
										
									}
								});
							} else {
								this.$message({
									message: res.data.msg,
									type: 'error',
									duration: 1500
								});
							}
						});
					}
				});
			},
			// 获取uuid
			getUUID () {
				return new Date().getTime();
			},
			// 返回
			back() {
				this.$router.go(-1);
			},
			tupianUploadChange(fileUrls) {
				this.ruleForm.tupian = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
			},
			binglibaogaoUploadChange(fileUrls) {
				this.ruleForm.binglibaogao = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
			},
			jianchabaogaoUploadChange(fileUrls) {
				this.ruleForm.jianchabaogao = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
			},
			huayanbaogaoUploadChange(fileUrls) {
				this.ruleForm.huayanbaogao = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
			},
			zhiliaofanganUploadChange(fileUrls) {
				this.ruleForm.zhiliaofangan = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
			},
		}
	};
</script>

<style rel="stylesheet/scss" lang="scss" scoped>
	.add-update-preview {
		padding: 20px;
		margin: 10px auto;
		max-width: 1200px;
		background: none;
		width: 100%;
		position: relative;
		.add-update-form {
			padding: 20px;
			background: #FFFFFF;
			display: flex;
			gap: 20px;
			width: 100%;
			position: relative;
			flex-wrap: wrap;
			.add-item.el-form-item {
				padding: 10px;
				margin: 0 0 10px;
				background: none;
				width: calc(50% - 10px);
				/deep/ .el-form-item__label {
					padding: 0 10px 0 0;
					color: #666;
					font-weight: 500;
					width: 120px;
					font-size: 14px;
					line-height: 40px;
					text-align: right;
				}
				/deep/ .el-form-item__content {
					margin-left: 120px;
				}
				.el-input {
					width: 100%;
				}
				.el-input /deep/ .el-input__inner {
					border: 0;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-input /deep/ .el-input__inner[readonly="readonly"] {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					width: 400px;
					font-size: 14px;
					height: 40px;
				}
				.el-input-number /deep/ .el-input__inner {
					text-align: left;
					border: 0;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-input-number /deep/ .is-disabled .el-input__inner {
					text-align: left;
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					width: 400px;
					font-size: 14px;
					height: 40px;
				}
				.el-input-number /deep/ .el-input-number__decrease {
					display: none;
				}
				.el-input-number /deep/ .el-input-number__increase {
					display: none;
				}
				.el-select {
					width: 100%;
				}
				.el-select /deep/ .el-input__inner {
					border: 0;
					border-radius: 4px;
					padding: 0 10px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-select /deep/ .is-disabled .el-input__inner {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 10px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					background: #eee;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-date-editor {
					width: 100%;
				}
				.el-date-editor /deep/ .el-input__inner {
					border: 0;
					border-radius: 4px;
					padding: 0 10px 0 30px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-date-editor /deep/ .el-input__inner[readonly="readonly"] {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 10px 0 30px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					background: #eee;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				/deep/ .el-upload--picture-card {
					background: transparent;
					border: 0;
					border-radius: 0;
					width: auto;
					height: auto;
					line-height: initial;
					vertical-align: middle;
				}
				/deep/ .upload .upload-img {
					border: 1px dashed rgba(64, 158, 255, 1);
					cursor: pointer;
					border-radius: 6px;
					color: rgba(64, 158, 255, 1);
					width: 80px;
					font-size: 32px;
					line-height: 80px;
					text-align: center;
					height: 80px;
				}
				/deep/ .el-upload-list .el-upload-list__item {
					border: 1px dashed rgba(64, 158, 255, 1);
					cursor: pointer;
					border-radius: 6px;
					color: rgba(64, 158, 255, 1);
					width: 80px;
					font-size: 32px;
					line-height: 80px;
					text-align: center;
					height: 80px;
					font-size: 14px;
					line-height: 1.8;
				}
				/deep/ .el-upload .el-icon-plus {
					border: 1px dashed rgba(64, 158, 255, 1);
					cursor: pointer;
					border-radius: 6px;
					color: rgba(64, 158, 255, 1);
					width: 80px;
					font-size: 32px;
					line-height: 80px;
					text-align: center;
					height: 80px;
				}
				/deep/ .el-upload__tip {
					color: #838fa1;
				}
				.el-textarea /deep/ .el-textarea__inner {
					border: 0;
					border-radius: 4px;
					padding: 12px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 120px;
				}
				.el-textarea /deep/ .el-textarea__inner[readonly="readonly"] {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 12px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 120px;
				}
				/deep/ .el-input__inner::placeholder {
					color: #123;
					font-size: 16px;
				}
				/deep/ textarea::placeholder {
					color: #123;
					font-size: 16px;
				}
				.editor {
					background-color: #fff;
					border-radius: 0;
					padding: 0;
					box-shadow: 0 0 6px rgba(75,223,201,.5);
					margin: 0;
					width: 100%;
					border-color: #ccc;
					border-width: 0;
					border-style: solid;
					height: auto;
				}
				.upload-img {
					width: 150px;
					height: 150px;
				}
				.viewBtn {
					border: 0;
					cursor: pointer;
					padding: 0 10px;
					margin: 0;
					color: #fff;
					display: inline-block;
					font-size: 14px;
					line-height: 30px;
					border-radius: 4px;
					outline: none;
					background: #FE7715;
					width: auto;
					height: 30px;
				}
				.viewBtn:hover {
					color: #666;
					background: rgba(64, 158, 255, .5);
				}
				.unviewBtn {
					border: 0;
					cursor: pointer;
					padding: 0 10px;
					margin: 0;
					color: #fff;
					display: inline-block;
					font-size: 14px;
					line-height: 30px;
					border-radius: 4px;
					outline: none;
					background: rgba(85, 85, 127, 1.0);
					width: auto;
					height: 30px;
				}
				.unviewBtn:hover {
					color: #666;
					background: rgba(85, 85, 127, .5);
				}
			}
			.add-btn-item {
				padding: 0;
				margin: 0;
				.submitBtn {
					border: 0;
					cursor: pointer;
					border-radius: 4px;
					padding: 0 15px;
					margin: 0 20px 0 0;
					outline: none;
					background: #FE7715;
					display: inline-block;
					width: auto;
					font-size: 14px;
					line-height: 40px;
					height: 40px;
					.icon {
						color: rgba(255, 255, 255, 1);
					}
					.text {
						color: rgba(255, 255, 255, 1);
					}
				}
				.submitBtn:hover {
					background: rgba(64, 158, 255, .5);
					.icon {
						color: #000;
					}
					.text {
						color: #000;
					}
				}
				.closeBtn {
					border: none;
					cursor: pointer;
					border-radius: 4px;
					padding: 0 15px;
					margin: 0 20px 0 0;
					outline: none;
					background: #E8E8E8;
					display: inline-block;
					width: auto;
					font-size: 14px;
					line-height: 40px;
					height: 40px;
					.icon {
						color: #6E6E6E;
					}
					.text {
						color: #6E6E6E;
					}
				}
				.closeBtn:hover {
					color: rgba(64, 158, 255, .5);
					border-color: rgba(64, 158, 255, .5);
					.icon {
						color: rgba(64, 158, 255, 0.5);
					}
					.text {
						color: rgba(64, 158, 255, 0.5);
					}
				}
			}
		}
	}
	.el-date-editor.el-input {
		width: auto;
	}
</style>
