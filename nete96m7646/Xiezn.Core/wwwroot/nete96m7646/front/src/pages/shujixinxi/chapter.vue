<template>
	<div class="chapterBox" :style='{"background":`${background}`}'>
		<div class="section-title" :style='{"padding":"0","margin":"0 1060px 20px 0","color":"#fff","borderRadius":"0px 0px 30px 30px","textAlign":"center","background":"#5FB6B8","display":"inline-block","width":"190px","fontSize":"22px","lineHeight":"60px","height":"60px"}'>{{detail.chaptertitle}}</div>
		<div class="section-content">
			<div class="content-sub-title">发布时间：{{detail.addtime}}</div>
			<el-divider></el-divider>
			<div class="operate">
				<div class="likeBtn" @click="zanClick">
					<span class="icon iconfont" :class="zanType?'icon-guanzhu-zhihui':'icon-guanzhu-zhihui'"></span>
					<span class="text">{{zanType?'取消点赞':'点赞'}}({{allZan}})</span>
				</div>
				<div class="collectBtn" @click="collectClick">
					<span class="icon iconfont" :class="collectType?'icon-shoucang12':'icon-shoucang10'"></span>
					<span class="text">{{collectType?'取消收藏':'收藏'}}({{allCollect}})</span>
				</div>
			</div>
			<el-divider></el-divider>
			<div class="content-detail ql-snow ql-editor" :style='{"fontSize":`${fontSize}px`,"color": `${color}`}' v-html="detail.content"></div>
			<el-divider></el-divider>
			<div style="display: flex;align-items: center;justify-content: center;width: 50%;position: fixed;bottom: 2%;left: 25%;">
				<el-button type="primary" size="small" @click="prepClick">上一章</el-button>
				<el-button type="success" size="small" @click="catalogueClick">目录</el-button>
				<el-button type="warning" size="small" @click="addBookmark">加入书签</el-button>
				<el-button type="primary" size="small" @click="nextClick">下一章</el-button>
			</div>
			<div style="position: fixed;right: 5%;bottom: 10%;display: flex;flex-direction: column;align-items: center;">
				<el-button type="primary" style="margin: 0 0 10px;" circle icon="el-icon-plus" size="small" @click="jiaClick"></el-button>
				<el-button type="danger" style="margin: 0 0 10px;" circle icon="el-icon-minus" size="small" @click="jianClick"></el-button>
				<el-color-picker v-model="background" style="margin: 0 0 10px;" size="small"></el-color-picker>
				<el-color-picker v-model="color" size="small" @change="colorChange"></el-color-picker>
			</div>
		</div>
	</div>
</template>

<script>
	export default {
    //数据集合
		data() {
			return {
				detail: {},
				id:'',
				chapterList:[],
				userid: localStorage.getItem('frontUserid'),
				fontSize: 18,
				background: '#ffffff',
				color: '#000',
				zanType:false,
				zanForm:{},
				allZan: 0,
				collectType: false,
				collectForm:{},
				allCollect: 0,
			}
		},
		created() {
			this.id = this.$route.query.id
			this.getDetail(1)
		},
		methods:{
			getZan() {
				this.$http.get('storeup/list', {
					params: {
						page: 1,
						limit: 1,
						type: 21,
						userid: localStorage.getItem('frontUserid'),
						tablename: 'chaptershujixinxi',
						refid: this.id
					}
				}).then(res=>{
					if(res.data&&res.data.code==0){
						if(res.data.data.list.length){
							this.zanType = true
							this.zanForm = res.data.data.list[0]
						}else{
							this.zanType = false
						}
					}
				})
			},
			getCollect() {
				this.$http.get('storeup/list', {
					params: {
						page: 1,
						limit: 1,
						type: 1,
						userid: localStorage.getItem('frontUserid'),
						tablename: 'chaptershujixinxi',
						refid: this.id
					}
				}).then(res=>{
					if(res.data&&res.data.code==0){
						if(res.data.data.list.length){
							this.collectType = true
							this.collectForm = res.data.data.list[0]
						}else{
							this.collectType = false
						}
					}
				})
			},
			getAllZan() {
				this.$http.get('storeup/list', {
					params: {
						page: 1,
						type: 21,
						tablename: 'chaptershujixinxi',
						refid: this.id
					}
				}).then(res => {
					if (res.data && res.data.code == 0) {
						this.allZan = Number(res.data.data.total)
					}
				})
			},
			getAllCollect() {
				this.$http.get('storeup/list', {
					params: {
						page: 1,
						type: 1,
						tablename: 'chaptershujixinxi',
						refid: this.id
					}
				}).then(res => {
					if (res.data && res.data.code == 0) {
						this.allCollect = Number(res.data.data.total)
					}
				})
			},
			zanClick() {
				if(this.zanType){
					this.$http.post('storeup/delete', [this.zanForm.id]).then(res => {
						if (res.data && res.data.code == 0) {
							this.$message.success('取消成功')
							this.getZan()
							this.getAllZan()
						}
					})
				}else{
					let data = {
						name: this.detail.chaptertitle,
						picture: '1',
						refid: this.detail.id,
						type: 21,
						tablename: 'chaptershujixinxi',
						userid: localStorage.getItem('frontUserid')
					}
					this.$http.post('storeup/add', data).then(res => {
						if (res.data && res.data.code == 0) {
							this.$message.success('点赞成功')
							this.getZan()
							this.getAllZan()
						}
					})
				}
			},
			collectClick() {
				if(this.collectType){
					this.$http.post('storeup/delete', [this.collectForm.id]).then(res => {
						if (res.data && res.data.code == 0) {
							this.$message.success('取消成功')
							this.getCollect()
							this.getAllCollect()
						}
					})
				}else{
					let data = {
						name: this.detail.chaptertitle,
						picture: '1',
						refid: this.detail.id,
						type: 1,
						tablename: 'chaptershujixinxi',
						userid: localStorage.getItem('frontUserid')
					}
					this.$http.post('storeup/add', data).then(res => {
						if (res.data && res.data.code == 0) {
							this.$message.success('收藏成功')
							this.getCollect()
							this.getAllCollect()
						}
					})
				}
			},
			colorChange(e){
				this.detail.content = this.detail.content.replace(/color:.*?(.*?).*?;/gi, ``)
			},
			jianClick(){
				this.fontSize--
			},
			jiaClick(){
				this.fontSize++
			},
			getDetail(type){
				this.$http.get('chaptershujixinxi/detail/' + this.id, {}).then(res => {
					if (res.data.code == 0) {
						this.detail = res.data.data;
						this.getZan()
						this.getAllZan()
						this.getCollect()
						this.getAllCollect()
						this.$http.get('bookmarkshujixinxi/page',{params: {
							chapterid: res.data.data.id,
							page: 1,
							limit: 1,
							sort: 'addtime',
							order: 'desc',
							userid: localStorage.getItem('frontUserid'),
						}}).then(rs=>{
							if(rs.data.data.list.length){
								this.$confirm('是否跳转到书签位置？') .then(_ => {
									setTimeout(()=>{
										window.scrollTo(0, Number(rs.data.data.list[0].progress))
									},100)
								}).catch(_ => {});
							}else {
								setTimeout(()=>{
									window.scrollTo( 0, 100 )
								},100)
							}
						})
						if(type){
							this.getChapterList()
						}
					}
				});
			},
			getChapterList(){
				this.$http.get('chaptershujixinxi/list', {
					params: {
						refid: this.detail.refid,
						limit: 1000,
					}
				}).then(res => {
					if (res.data.code == 0 && res.data.data.list.length > 0) {
						this.chapterList = res.data.data.list
					}
				});
			},
			prepClick(){
				for(let x in this.chapterList){
					if(this.chapterList[x].id==this.id){
						if(x==0){
							this.$message.warning('没有上一章了!')
							return false
						}
						this.id = this.chapterList[Number(x) - 1].id
						this.getDetail()
						break;
					}
				}
			},
			catalogueClick(){
				history.back()
			},
			nextClick(){
				for(let x in this.chapterList){
					if(this.chapterList[x].id==this.id){
						if(x==this.chapterList.length - 1){
							this.$message.warning('已经是最后一章了!')
							return false
						}
						this.id = this.chapterList[Number(x) + 1].id
						this.getDetail()
						break;
					}
				}
			},
			addBookmark(){
				this.$confirm('是否加入书签？') .then(_ => {
					let params = {
						chapterid: this.detail.id,
						chapternum: this.detail.chapternum,
						chaptertitle: this.detail.chaptertitle,
						progress: document.documentElement.scrollTop,
						userid: localStorage.getItem('frontUserid'),
					}
					this.$http.post('bookmarkshujixinxi/add',params).then(rs=>{
						this.$message.success('加入成功！')
					})
				}).catch(_ => {});
			},
		}
	}
</script>

<style rel="stylesheet/scss" lang="scss" scoped>
	.chapterBox{
		padding: 0 0 20px;
		margin: 0px auto;
		color: #666;
		background: #fff;
		width: 1200px;
		font-size: 16px;
		position: relative;
	}
	.section {
		width: 900px;
		margin: 0 auto;
	}
	.operate {
				padding: 10px 0px;
				display: flex;
				width: 100%;
				justify-content: flex-end;
				align-items: center;
				.likeBtn {
						cursor: pointer;
						padding: 0 15px;
						background: none;
						display: flex;
						justify-content: center;
						align-items: center;
						.icon {
								margin: 0 5px 0 0;
								color: #333;
								font-size: 16px;
								line-height: 40px;
							}
			.text {
								color: #333;
								font-size: 16px;
								line-height: 40px;
							}
		}
		.likeBtn:hover {
						.icon {
							}
			.text {
							}
		}
		.collectBtn {
						cursor: pointer;
						padding: 0 15px;
						display: flex;
						justify-content: center;
						align-items: center;
						.icon {
								margin: 0 2px 0 0;
								color: #333;
								font-size: 14px;
								line-height: 40px;
							}
			.text {
								color: #333;
								font-size: 14px;
								line-height: 40px;
							}
		}
		.collectBtn:hover {
						.icon {
							}
			.text {
							}
		}
	}
	.section-content {
		margin-top: 30px;
	}
	.content-title {
		text-align: center;
		font-size: 22px;
		font-weight: bold;
	}
	.content-sub-title {
		text-align: center;
		margin-top: 20px;
		color: #888888;
		font-size: 14px;
	}
</style>
